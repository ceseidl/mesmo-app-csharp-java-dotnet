# V039 - medições reais (18/11/2026, esta máquina, Windows 11)

App: API de tarefas em memória. POST /tasks (201 / 400 se título vazio), PUT /tasks/{id}/done (200 / 404), GET /tasks.
Saídas idênticas nas duas linguagens (diff: só a "reason phrase" do HTTP/1.1; Tomcat não envia "Created/OK"). Ver saida-*-chamadas.txt.

| | C# (ASP.NET Core, .NET 10.0.404) | Java (Spring Boot 4.1.2, JDK 25.0.5, Maven 3.9.16) |
|---|---|---|
| Arquivo de código | Program.cs: 35 linhas | TasksApiApplication.java: 62 linhas |
| Arquivo de build | .csproj: 9 linhas | pom.xml: 30 linhas |
| Dependências extras | 0 (framework do SDK) | 1 (spring-boot-starter-webmvc) |
| Tempo até 1ª resposta (4 runs) | 671-1834 ms (estável ~680 ms) | 3257-3861 ms |
| Memória (working set, após 1 req) | ~54 MB | ~195-200 MB |
| Artefato | pasta bin/Release 211 KB (+ runtime instalado) | fat jar 19,97 MB (inclui Tomcat/Spring) |
| 1º build | dotnet build: ~8 s | mvn package: ~50 s (inclui download de dependências) |

Ressalvas (dizer no vídeo): 1 máquina, 4 execuções, JVM sem ajuste, sem AOT/GraalVM/virtual threads/CDS; Java teve o `record` + Spring, sem Lombok; C# usa minimal API. Linhas de Java incluem 11 imports. Memória/tempo variam por configuração.
Armadilha desta máquina (não é de linguagem): JDK 25 falhou com "Unable to establish loopback connection" (Selector) até usar -Djdk.net.unixdomain.tmpdir=<pasta curta>. Não entra no vídeo como defeito do Java.
Não mostrar nem citar: caminho com nome de usuário (saídas já limpas), Windows build.
Binários rodados de C:\tmp-j (cópia sem espaços/acentos); apagar depois.

## Testes (18/11/2026)
4 testes por lado (201 criar, 400 título vazio, 200 marcar feita, 404 inexistente). C#: xUnit + WebApplicationFactory (+ `public partial class Program;`), 4 passam, 749 ms. Java: JUnit + MockMvc (@SpringBootTest, @DirtiesContext por teste), 4 passam, 9,19 s (sobe o contexto a cada teste; com contexto compartilhado seria menor).
Quebra de propósito (validação do título removida) nos dois: falha só o teste do título vazio. C#: Expected BadRequest / Actual Created. Java: Status expected:<400> but was:<201>. Validação devolvida; tudo passa de novo.
Java precisou de JAVA_TOOL_OPTIONS=-Djdk.net.unixdomain.tmpdir=<pasta curta> também no mvn test (problema desta máquina).
