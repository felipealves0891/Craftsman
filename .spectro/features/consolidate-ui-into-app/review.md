<!-- spectro-managed: true -->
# Revisão: Consolidar a interface no App

**Decisão** `needs_human_review`

**Revisão de código** `56e031bfc4c62ba881f59740f05e3e50fd31ddf8`, comparada com `develop`.

## Evidências examinadas

- Especificação, clarificações, plano, tarefas, constituição, configuração Spectro e diff do commit. O pacote independente está em `reviews/review-20261206T164315Z/`. A validação de rastreabilidade encontrou vínculos para os sete requisitos e restrições e para os cinco critérios de aceite.
- O relatório `gates.json` e os logs da execução `gate-20261206T164049Z` correspondem ao commit revisado. Conferi o hash da configuração, os hashes dos artefatos e a presença dos logs. Build, 433 testes, consulta NuGet configurada e cobertura passaram pelos limiares executáveis.

## Requisitos verificados

| Critério | Evidência de revisão |
|---|---|
| `AC-001` | O diff confirma a transferência de todos os componentes, imports e ativos. Nos componentes e nas views, as alterações de conteúdo se limitam aos namespaces. Os testes HTTP de pedidos e produção verificam resposta e conteúdo renderizado em rotas representativas. |
| `AC-002` | O `.csproj` do UI saiu da solução, do App e do Dockerfile. A busca no commit não encontrou referências operacionais ao projeto ou caminho antigo. Build e os testes de componentes e de caminhos de arquivos passaram. O App mantém `net10.0` e as referências a Domains e Infra. |
| `AC-003` | O Dockerfile restaura e publica o App com SDK e runtime .NET 10. A implementação registrou publicação e HTTP 200 em `/Account/AccessDenied` e nos ativos estáticos. O aceite Docker foi observado durante a implementação, e a revisão atual conferiu o caminho de publicação estaticamente. |
| `AC-004` | As referências de `docs/manual_orders.md` apontam para o componente de pedido manual em `src/App/Components/ManualOrders`. |
| `AC-005` | O diff mantém ações, parâmetros e campos dos formulários. Os testes HTTP em `OrdersProductionMutationTests` cobrem mutações válidas, autorização insuficiente e antiforgery ausente, incluindo verificações de ausência de efeitos nas rejeições representativas. |

## Achados

| ID | Severidade | Categoria | Local | Evidência | Impacto | Recomendação | Retorno |
|---|---|---|---|---|---|---|---|
| `FINDING-001` | Medium | Consistência | `.spectro/constitution.md`, convenções de testes e requisitos mínimos de qualidade. `.spectro/config.yaml`, `gates.commands.coverage`. | A constituição registra 90% de linhas e 75% de branches globais. O comando aplica 85% e 60%. O log mede 88,68% e 74,19%, respectivamente. | O resultado `passed` atende ao comando executado. A conformidade com os mínimos da constituição depende da resolução da divergência. | Obter decisão do responsável sobre a política aplicável. Se os limiares da constituição prevalecerem, executar o gate correspondente e tratar as lacunas. Qualquer ajuste de política exige aprovação explícita. | `human_review`, depois `gates` se houver alteração de política ou implementação. |
| `FINDING-002` | Low | Consistência | `tasks.md`, `TASK-004` e evidências da implementação. | A tarefa ainda descreve o gate formal como pendente por falta de PowerShell e commit. A execução atual demonstra que ambos os pré-requisitos foram atendidos. | O histórico da tarefa pode levar a uma interpretação incorreta do motivo da pendência atual. | Atualizar a tarefa com a execução `gate-20261206T164049Z` e registrar que a decisão pendente é sobre os limiares. Regenerar evidências se o artefato revisado mudar. | `gates`. |

## Segurança e riscos residuais

- Revisão de segurança parcial. O escopo incluiu o diff de views, componentes, formulários, integração MVC e publicação. Comparei os imports e o conteúdo movido, conferi os testes HTTP representativos e consultei o resultado do gate NuGet. Nenhum achado de segurança foi identificado nesse escopo. A revisão não incluiu scanner independente de segredos nem execução manual de todas as telas e operações.
- A medição de código alterado exibiu `N/A` porque o relatório registrou zero linhas instrumentadas entre as linhas C# modificadas. A validação funcional disponível é composta por análise do diff, testes de componentes, testes HTTP representativos e o teste de contêiner registrado na implementação.
- Nenhum achado Critical ou High. A decisão humana pendente trata da divergência documental de cobertura e da aprovação final prevista pelo workflow.
