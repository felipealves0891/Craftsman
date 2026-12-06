<!-- spectro-managed: true -->
# Plano: Consolidar a interface no App

## Contexto e objetivo técnico

- `src/App` é o host ASP.NET Core. Suas views MVC renderizam componentes do projeto Razor `src/UI` por meio de `<component render-mode="Static">`. O App já registra `AddRazorComponents`, serve arquivos estáticos e configura autenticação, autorização e rotas MVC em `Program.cs`.
- A solução, o App e a etapa de restore do Dockerfile referenciam o UI. Os testes já referenciam o App e acessam tipos do UI via dependência transitiva. O objetivo técnico é compilar e publicar a interface no assembly `Craftsman`.

## Solução proposta

- Mover a árvore `src/UI/Components` para `src/App/Components`, mantendo a organização por área. Mover `_Imports.razor` para `src/App/Components/_Imports.razor` para manter suas diretivas no escopo da árvore transferida. Integrar `background.png` e `exampleJsInterop.js` ao `wwwroot` do App, conferindo colisões e o acesso aos recursos na publicação.
- Usar `Craftsman.Components.*` para os componentes e `SelectOption`. Ajustar imports Razor, as views MVC consumidoras e os testes `CatalogAndFinanceComponentTests` e `ProductionIndexPageTests`. Preservar a convenção vigente de cobertura aplicada pelos imports.
- Remover o `.csproj` do UI, sua entrada em `Craftsman.slnx`, o `ProjectReference` no App e o `COPY` correspondente no Dockerfile. Atualizar os caminhos vigentes em `docs/manual_orders.md`. Manter o SDK Web e `net10.0` no App, as imagens Docker .NET 10 e as dependências existentes de Domains e Infra.

## Arquitetura e contratos

- O fluxo continua sendo requisição MVC, controller, view `.cshtml` e componente Razor estático. A view continua passando os mesmos parâmetros aos componentes. Formulários continuam publicando nas ações existentes com os mesmos campos e tokens antiforgery.
- Preservar mensagens, validações e o tratamento existente de falhas e conflitos de concorrência. Serviços, transações, persistência e telemetria mantêm os contratos atuais. A mudança é na compilação e publicação da interface. Os diagnósticos serão os erros de compilação Razor, os resultados HTTP e os logs já disponíveis no host.

## Alternativas consideradas

- Manter `Craftsman.UI.*` como namespace dentro do App reduziria mudanças imediatas nos imports. Os consumidores identificados estão no repositório e podem ser atualizados junto com a transferência, o que permite alinhar namespaces à estrutura do App.
- Reescrever componentes em views MVC ampliaria o diff e exigiria revalidar a lógica de apresentação. O host já renderiza os componentes Razor existentes de forma estática.

## Riscos e compatibilidade

- Imports fora de escopo e namespaces incorretos podem quebrar a compilação Razor. Verificar os componentes, o tipo compartilhado e as views em um build a partir de checkout limpo.
- Recursos da biblioteca podem mudar de URL após a publicação. A busca literal no código versionado não encontrou consumidores de `_content/Craftsman.UI`, `background.png` ou `exampleJsInterop`. Verificar o carregamento dos recursos usados pelas telas e a presença dos dois arquivos transferidos na publicação.
- A constituição registra cobertura global de 90% de linhas e 75% de branches, enquanto o comando configurado usa 85% e 60%. Executar o gate configurado, registrar também o resultado frente aos limiares da constituição e encaminhar eventual divergência de aprovação ao responsável. Qualquer mudança nos limiares fica fora do escopo.

## Estratégia de testes

- `AC-001` — Executar os testes existentes de componentes e conferir as rotas consumidoras em execução local, incluindo renderização, navegação, formulários e recursos. Cobrir uma tela representativa na imagem publicada e verificar a entrega dos recursos estáticos.
- `AC-002` — Conferir ausência do projeto e de referências operacionais com busca no repositório. Executar restore da solução e os gates Spectro de build com avisos como erros, testes, dependências e cobertura. Registrar os resultados de cada gate (`NFR-002`).
- `AC-003` — Construir a imagem pelo Dockerfile com contexto na raiz. Iniciar com configuração de teste e verificar via HTTP a renderização de uma rota que usa componente transferido. Registrar os pré-requisitos de ambiente e o resultado.
- `AC-004` — Conferir os caminhos e referências de linha na documentação operacional após a migração.
- `AC-005` — Usar a infraestrutura HTTP existente em `tests/Craftsman.Tests/Integration/Http` para verificar uma operação afetada com autorização e antiforgery. Cobrir requisição autorizada e válida, recusa por falta de permissão e recusa por token ausente ou inválido. Conferir ausência de alteração de dados nos casos rejeitados. Revisar a preservação de autenticação, validação, limites, mensagens e chamadas aos serviços (`NFR-001`). Complementar os testes existentes se os casos relevantes estiverem descobertos.

## Rastreabilidade

| Requisito | Critério de aceite | Tarefa |
|---|---|---|
| `FR-001` | `AC-001` | `TASK-001`, `TASK-004` |
| `FR-002` | `AC-002`, `AC-003` | `TASK-001`, `TASK-002`, `TASK-004` |
| `FR-003` | `AC-004` | `TASK-002` |
| `NFR-001` | `AC-005` | `TASK-001`, `TASK-003` |
| `NFR-002` | `AC-002` | `TASK-003`, `TASK-004` |
| `CON-001` | `AC-001`, `AC-002` | `TASK-001`, `TASK-002` |
| `CON-002` | `AC-002`, `AC-003` | `TASK-002`, `TASK-004` |
