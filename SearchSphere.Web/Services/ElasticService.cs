using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.Core.Bulk;
using Elastic.Clients.Elasticsearch.QueryDsl;
using SearchSphere.Web.Models;

namespace SearchSphere.Web.Services
{
    public class ElasticService
    {

        private readonly ElasticsearchClient _client;
        private const string IndexName = "hotels";

        public ElasticService()
        {
            var settings = new ElasticsearchClientSettings(new Uri("http://localhost:9200"))
                .DefaultIndex(IndexName);

            _client = new ElasticsearchClient(settings);
        }


        public async Task CreateIndexIfNotExistsAsync()
        {
            var exists = await _client.Indices.ExistsAsync(IndexName);
            if (exists.Exists) return;

            await _client.Indices.CreateAsync(IndexName);
        }

        public async Task IndexHotelAsync(Hotel hotel)
        {
            await _client.IndexAsync(hotel, i => i
                .Index(IndexName)
                .Id(hotel.Id)
            );
        }

        public async Task IndexManyAsync(IEnumerable<Hotel> hotels)
        {
            var operations = new List<IBulkOperation>();

            foreach (var h in hotels)
            {
                operations.Add(new BulkIndexOperation<Hotel>(h)
                {
                    Index = IndexName,
                    Id = h.Id
                });
            }

            var request = new BulkRequest(IndexName)
            {
                Operations = operations
            };

            await _client.BulkAsync(request);
        }

        // basic search with typo-tolerance OR terms
        //public async Task<List<Hotel>> SearchAsync(string query)
        //{
        //    if (string.IsNullOrWhiteSpace(query))
        //        return new List<Hotel>();

        //    var response = await _client.SearchAsync<Hotel>(s => s
        //        .Index(IndexName)
        //        .Query(q => q
        //            .MultiMatch(m => m
        //                .Fields(new[] { "name", "city", "description", "amenities" })
        //                .Query(query)
        //                .Fuzziness(new Fuzziness("Auto")) // typo-tolerance
        //            )
        //        )
        //    );

        //    return response.Documents.ToList();
        //}

        // basic search with typo-tolerance AND terms

        //public async Task<List<Hotel>> SearchAsync(string query)
        //{
        //    if (string.IsNullOrWhiteSpace(query))
        //        return new List<Hotel>();

        //    var words = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        //    var response = await _client.SearchAsync<Hotel>(s => s
        //        .Index(IndexName)
        //        .Query(q => q
        //            .Bool(b =>
        //            {
        //                foreach (var word in words)
        //                {
        //                    b.Must(mu => mu
        //                        .MultiMatch(m => m
        //                        .Fields("name,city,description,amenities")
        //                            .Query(word)
        //                            .Operator(Elastic.Clients.Elasticsearch.QueryDsl.Operator.And)
        //                            .Fuzziness(new Fuzziness("Auto"))
        //                        )
        //                    );
        //                }
        //            })
        //        )
        //    );

        //    return response.Documents.ToList();
        //}



        public async Task<List<Hotel>> IntentSearchAsyncSearchAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return new List<Hotel>();


            var tokens = query.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            bool isCheap = tokens.Contains("cheap");
            bool isLuxury = tokens.Contains("luxury");
            bool isFamily = tokens.Contains("family");

            // remove intent keywords from the real search query
            var cleanedQuery = string.Join(" ",
                tokens.Where(t => t != "cheap" && t != "luxury" && t != "family")
            );


            var response = await _client.SearchAsync<Hotel>(s => s
                .Index(IndexName)
                .Sort(srt => srt
                .Score(sc => sc.Order(SortOrder.Desc)))
                .Query(q => q
                .FunctionScore(fs =>
                {
                    fs.Query(q2 => q2
                        .MultiMatch(mm => mm
                            .Fields(new[] { "name", "city", "description", "amenities" })
                            .Query(cleanedQuery)
                            .Fuzziness(new Fuzziness("AUTO"))
                            .Operator(Operator.And)
                        )
                    );

                    if (isCheap)
                    {
                        fs.Functions(f => f
                            .FieldValueFactor(ff => ff
                                .Field("pricePerNight")
                                .Modifier(FieldValueFactorModifier.Reciprocal)
                                .Factor(10000)
                                .Missing(10000)
                            ).Weight(10)
                        );
                    }

                    if (isLuxury)
                    {
                        fs.Functions(f => f
                            .FieldValueFactor(ff => ff
                                .Field("rating")
                                .Modifier(FieldValueFactorModifier.Square)
                                .Factor(5)
                                .Missing(1)
                            ).Weight(8)
                        );
                    }

                    if (isFamily)
                    {
                        fs.Functions(f => f
                            .Filter(qf => qf
                                .Term(t => t
                                    .Field("amenities")
                                    .Value("family")
                                )
                            ).Weight(20)
                        );
                    }

                    fs.ScoreMode(FunctionScoreMode.Multiply);
                    fs.BoostMode(FunctionBoostMode.Multiply);
                })
            )

            );

            return response.Documents.ToList();
        }




    }
}