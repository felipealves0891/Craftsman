<!-- spectro-managed: true -->
# Revisão: Identificadores legíveis na produção do detalhe do pedido

- **Review ID:** `review-20261206T220000Z`
- **Decisão:** `changes_requested`
- **Revisão de código:** `5b40f049b146a9463fc4cdddc6c47e8d5fe42041` como `HEAD`, com alterações de implementação não commitadas no working tree. O pacote preserva o diff local e os hashes dos artefatos disponíveis.
- **Rastreabilidade:** `validate_traceability.ps1` retornou `complete`; todos os requisitos (`FR`, `NFR`, `CON`) têm tarefas e todos os critérios `AC-001` a `AC-004` têm indicação de validação.

## Artefatos examinados

- `spec.md`, `clarifications.md`, `plan.md` e `tasks.md`.
- Pacote independente em `reviews/review-20261206T220000Z/` (`review-packet.md`, `manifest.json`, `diff.patch`, `traceability.json`).
- Consulta do pedido, modelo de tarefa, composição Razor, componente da aba Produção e testes de serviço/renderização.
- `ProductRepository` e entidade de domínio `Product` para verificar o comportamento de nome vazio.
- Evidências registradas em `tasks.md`: build, testes direcionados, suíte completa, vulnerabilidades de pacotes e cobertura.

## Requisitos verificados

- `AC-001`: a célula da tarefa renderiza os oito primeiros caracteres do GUID.
- `AC-002`: o nome é projetado para a tarefa e a célula apresenta o ID do produto se receber nome vazio ou se o produto não for encontrado. O caso de entidade persistida com nome vazio não está coberto e falha antes da apresentação (ver `FINDING-001`).
- `AC-003`: o formulário continua enviando o GUID completo da tarefa no campo oculto `id`; teste de renderização cobre a preservação.
- `AC-004`: o componente mantém quantidade, status e controles; teste de renderização verifica esses campos.
- `NFR-001`: a mudança é de apresentação e não altera dados persistidos.

## Achados

### FINDING-001 — Fallback não alcança produto persistido com nome vazio

- **Severidade:** Medium
- **Categoria:** Functional
- **Localização:** `src/App/Services/OrderQueryService.cs` no carregamento do catálogo; `src/Infra/Repositories/ProductRepository.cs` em `LoadProductsAsync`/`ToModel`; `src/Domains/ProductCatalog/Entities/Product.cs` no construtor.
- **Evidência:** `OrderQueryService.GetDetailAsync` usa `IProductRepository.ListAsync`. Esse método materializa todas as entidades de produto via `ToModel`; `ToModel` chama `new Product(...)`, e o construtor lança `ArgumentException` se `Name` estiver vazio ou em branco. Assim, um produto persistido nesse estado faz a consulta do catálogo falhar antes de a apresentação executar seu fallback. O teste de consulta cobre produto ausente, e o teste Razor cobre `ProductName` em branco isoladamente, mas nenhum cobre entidade persistida com nome vazio.
- **Impacto:** o comportamento explicitamente pedido para nome vazio não está garantido no fluxo real; o detalhe pode falhar ao carregar ao invés de mostrar o ID do produto.
- **Recomendação:** buscar os nomes para os IDs das tarefas por uma projeção de leitura que preserve texto vazio, sem instanciar `Product` e sem relaxar sua invariável; adicionar teste de integração com entidade persistida de nome vazio e verificar o fallback pelo ID.
- **Return stage:** `implement`
- **Remediação rastreada:** `TASK-REV-001` foi adicionada a `tasks.md` pelo script oficial.

### FINDING-002 — Evidência de cobertura não mede o código novo

- **Severidade:** Low
- **Categoria:** Consistency
- **Localização:** evidências de `tasks.md` e `reviews/review-20261206T220000Z/manifest.json`.
- **Evidência:** o gate de cobertura informou `Linhas C# modificadas no Git: 0`, `Linhas instrumentadas modificadas: 0` e cobertura de código novo `N/A`. O manifesto registra o `HEAD`, enquanto a implementação permanece não commitada; o pacote é um snapshot imutável anterior às tarefas de remediação registradas durante a revisão. Não há `gates.json` desta feature.
- **Impacto:** os valores totais de linha e branch foram medidos, mas as metas de cobertura do código novo não foram avaliadas neste diff.
- **Recomendação:** depois da remediação e da consolidação do diff, executar `spectro-gates` em revisão commitada e registrar seu `gates.json`/evidências antes da aprovação final.
- **Return stage:** `gates`

### FINDING-003 — Progresso contradiz o status das tarefas

- **Severidade:** Low
- **Categoria:** Consistency
- **Localização:** `tasks.md`, seção `Progresso`.
- **Evidência:** a tabela marca `TASK-001`, `TASK-002` e `TASK-003` como `completed`, mas a seção de progresso diz `Concluídas: nenhuma`.
- **Impacto:** o estado do trabalho não é consistente para a próxima etapa Spectro.
- **Recomendação:** sincronizar a seção de progresso com os estados da tabela e incluir `TASK-REV-001` e `TASK-REV-002` como pendentes.
- **Return stage:** `implement`
- **Remediação rastreada:** `TASK-REV-002` foi adicionada a `tasks.md`.

## Testes, gates e segurança

- Build `dotnet build Craftsman.slnx --no-restore --warnaserror -v minimal`: passou sem avisos/erros antes da última alteração defensiva do fallback; a compilação dos testes direcionados após essa alteração também passou.
- Testes direcionados de consulta e renderização após a última alteração: 2 passaram.
- Suíte completa: 451 passaram fora da sandbox. A tentativa na sandbox falhou por falta de acesso ao diretório de chaves ASP.NET; a execução autorizada fora da sandbox passou.
- `dotnet list package --vulnerable`: nenhum pacote vulnerável reportado nos quatro projetos.
- Gate de cobertura: resultado geral `true`, cobertura total de linhas 90,81% e branches 75,25%; cobertura nova `N/A` (ver `FINDING-002`).
- Segurança: revisão manual dos dados exibidos e do formulário de ações; Razor mantém codificação padrão de texto e o ID completo da tarefa segue nos parâmetros existentes protegidos por antiforgery. Nenhum scanner de segredos foi executado. Nenhum achado crítico/alto identificado.

## Riscos residuais

- O caso de nome vazio em dados persistidos exige correção antes de considerar `AC-002` totalmente atendido.
- A cobertura de linhas/branches novas ainda precisa ser medida contra uma revisão consolidada.
- A especificação contém pequenos problemas editoriais (`a nome` em `CON-001`) e a seção de progresso está divergente; isso não altera comportamento.

## Decisão final

`changes_requested`. Não há achados Critical ou High. Resolver `FINDING-001`; atualizar os artefatos de progresso e executar os gates na revisão consolidada para fechar os achados de consistência.





