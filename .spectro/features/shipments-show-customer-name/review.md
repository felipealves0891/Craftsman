<!-- spectro-managed: true -->
# Revisão: Exibir cliente na lista de envios

## Escopo e evidências

- Especificação e esclarecimentos: `spec.md`, `clarifications.md`.
- Plano e tarefas: `plan.md`, `tasks.md`; a validação automática de rastreabilidade não encontrou requisitos nem critérios sem vínculo.
- Gates: `gates.json`, execução `gate-20261208T124532Z`, revisão de código `f97c62fb0ae97cf32cbaf381bbcd1dc58536675d`.
- Revisão: HEAD `a15706baf6674c09551ed76828d7ed0365245b7c`; verificado que `src` e `tests` não diferem entre HEAD e a revisão dos gates. Pacote independente: `reviews/review-20261208-final/`.
- Gates configurados: build, testes (457 aprovados) e segurança passaram. A cobertura total foi 90,96% de linhas e 75,63% de branches.
- A cobertura configurada comparou contra `develop`, que já contém o commit da feature: o relatório registrou zero linhas C# novas e métricas de código novo como `N/A`. Medição suplementar contra `origin/develop` executou 457 testes e encontrou 75% de cobertura de linhas novas (mínimo 90%) e `N/A` de branches novos (mínimo 85%). As linhas descobertas foram `ShippingAppService.cs:70-72`.

## Escopo e comportamento revisados

- `FR-001` / `AC-001`: o componente troca o cabeçalho `Pedido` por `Cliente`.
- `FR-002` / `AC-002`: `ShippingAppService.ListAsync` associa o nome ao envio usando o `OrderId`; view e componente passam a exibir o nome.
- `FR-003` / `AC-003`: a view mapeia cliente nulo, vazio ou em branco para `-`.
- `NFR-001`, `CON-002` / `AC-004`: a linha continua mantendo o ID do envio para os formulários de status; o teste de componente verifica token antifalsificação e ID postado.
- A associação e a ausência de cliente têm teste de serviço; a apresentação tem teste de componente e teste do adaptador da view.
- Revisão de segurança: a alteração é uma projeção de leitura; não cria endpoint, entrada, autorização, persistência ou dependência. O nome do cliente é renderizado pelo Razor, com codificação HTML padrão. As ações POST e a validação antifalsificação existentes permanecem.

## Achados

| ID | Severidade | Categoria | Localização | Evidência | Impacto | Recomendação | Etapa de retorno | Status |
|---|---|---|---|---|---|---|---|---|
| `FINDING-001` | High | test | `src/App/Services/ShippingAppService.cs:69-72`; gate de cobertura | Medição contra `origin/develop`: cobertura de linhas novas em 75%, abaixo do mínimo configurado de 90%; linhas 70-72 descobertas. O gate padrão passou porque sua base `develop` já continha a feature e, portanto, não mediu linhas novas. | A cobertura exigida para o código alterado não foi demonstrada e a execução padrão dos gates ocultou essa lacuna ao comparar o commit consigo mesmo. | Adicionar teste focado cobrindo o mapper `ToViewModel` e repetir cobertura contra uma revisão anterior à feature. | `implement` | Aberto; tarefa `TASK-REV-001` registrada em `tasks.md`. |

## Riscos residuais

- A listagem consulta a projeção completa de pedidos existente, que também carrega itens, embora precise apenas do nome do cliente. Não foi medida a escala nem o custo dessa consulta; considerar uma projeção em lote menor se volume ou latência observados justificarem.
- Não foram identificados defeitos funcionais ou achados de segurança nesta revisão estática e baseada nos testes disponíveis.

## Decisão

- `changes_requested`
- Justificativa: a rastreabilidade está completa e o comportamento revisado atende à especificação, mas a cobertura de linhas novas não alcança o limite obrigatório quando medida contra a revisão anterior à feature. Retornar a `spectro-implement` para concluir `TASK-REV-001` e depois executar novamente os gates e a revisão.
