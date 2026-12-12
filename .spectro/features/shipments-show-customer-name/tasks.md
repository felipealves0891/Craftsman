<!-- spectro-managed: true -->
# Tarefas: Exibir cliente na lista de envios

| ID | Tarefa | Requisito | Critério de aceite | Dependências | Componentes afetados | Critério de conclusão / testes esperados | Risco |
|---|---|---|---|---|---|---|---|
| `TASK-001` | Enriquecer o modelo de listagem de envios com o nome do cliente do pedido correspondente e cobrir associação e ausência de nome. | `FR-002`, `FR-003`, `CON-001` | `AC-002`, `AC-003` | Nenhuma | `ShippingAppService`, `ShipmentListItemViewModel`, `ShippingAppServiceTests` | Nome associado pelo `OrderId`; `null`, vazio ou whitespace tratados segundo o contrato de apresentação (`-`); teste de serviço cobre pedidos distintos e caso sem nome. | Consulta de pedidos adicional pode afetar custo da listagem; usar consulta em lote existente e evitar N+1. |
| `TASK-002` | Trocar a coluna visível para `Cliente`, propagar o nome até a linha Razor e preservar as ações de status. | `FR-001`, `FR-002`, `FR-003`, `NFR-001`, `CON-001`, `CON-002` | `AC-001`, `AC-002`, `AC-003`, `AC-004` | `TASK-001` | `Views/Shipments/Index.cshtml`, `ShipmentsIndexPage.razor`, testes de componentes e views | Testes verificam cabeçalho e valor, fallback `-`, GUID do pedido não exibido na coluna, e botões/formulários continuam postando o ID correto do envio. | Alteração do contrato interno do componente pode exigir atualização de construtores de `ShipmentRow` em testes. |

## Regras de execução

- Implementar apenas a alteração de listagem especificada; não mudar endpoint, domínio, persistência, filtros ou outras telas.
- Preservar validação antifalsificação e associação das ações pelo ID do envio.
- Executar testes focados após a implementação; não considerar testes ou gates executados durante esta etapa de planejamento.

## Progresso

- `TASK-001`: completed
- `TASK-002`: completed
- `TASK-REV-001`: pending (`FINDING-001`)
- Bloqueadas: nenhuma
- Validação: `dotnet test Craftsman.slnx --no-restore` — aprovado, 457 testes.

## TASK-REV-001 - Remediate FINDING-001

- **Status:** pending
- **Finding:** FINDING-001
- **Severity:** High
- **Return stage:** implement
- **Description:** Increase coverage of the newly changed ShippingAppService mapper lines (69-72) to meet the configured 90% new-line threshold; add a focused test for ToViewModel and rerun coverage against the pre-feature base revision.
- **Dependencies:** none
- **Completion criteria:** Finding is resolved and relevant gates/review evidence are renewed.
- **Expected tests:** Add or update behavior-focused coverage as required.

