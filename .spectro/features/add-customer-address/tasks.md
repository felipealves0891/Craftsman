<!-- spectro-managed: true -->
# Tarefas — Endereço do cliente

| ID | Tarefa | Requisito | Critério de aceite | Dependências | Status |
|---|---|---|---|---|---|
| `TASK-001` | Modelar o endereço opcional em Vendas. | `FR-001`, `FR-002`, `CON-001` | `AC-001`, `AC-006` | Aprovação do plano | completed |
| `TASK-002` | Persistir, consultar e atualizar o endereço com migração compatível e auditoria protegida. | `FR-001`, `FR-002`, `NFR-001`, `NFR-002`, `CON-001`, `CON-002` | `AC-001`, `AC-002`, `AC-003`, `AC-006` | `TASK-001` | completed |
| `TASK-003` | Exibir o endereço no bloco Cliente dos detalhes do pedido. | `FR-003`, `NFR-003` | `AC-004`, `AC-005` | `TASK-002` | completed |
| `TASK-004` | Verificar regressões, gates e segurança. | Todos os requisitos e restrições | `AC-001` a `AC-006` | `TASK-003` | completed |

## Critérios de conclusão por tarefa

- `TASK-001` — Componentes: `Customer`, testes de Vendas. Concluir quando o modelo aceitar texto livre opcional e os chamadores anteriores continuarem válidos. Testar criação sem endereço e preservação do endereço ao atualizar contato. Risco de regressão na assinatura e normalização do modelo.
- `TASK-002` — Componentes: `ICustomerRepository`, `CustomerRepository`, `CustomerEntity`, `CustomerConfiguration`, `OrderRepository`, migração e snapshot, auditoria do EF. Concluir quando a migração preservar registros e vínculos, os dois repositórios materializarem o endereço e a atualização explícita gravar somente o campo pretendido. Testar persistência em novos contextos, migração PostgreSQL com dados anteriores, resolução por nome normalizado, atualização de contato após leitura anterior, auditoria sem o endereço e atualização de cliente inexistente sem alteração persistida. Riscos de sobrescrita, incompatibilidade de esquema e vazamento na auditoria.
- `TASK-003` — Componentes: `OrderQueryService`, `OrderDetailViewModel`, `Details.cshtml`, `OrderDetailsPage.razor` e testes HTTP. Concluir quando a consulta devolver o endereço do cliente vinculado e o bloco Cliente o renderizar como texto somente se presente. Testar acesso permitido e negado e os três cenários de vínculo com endereço, vínculo sem endereço e ausência de vínculo. Riscos de exposição fora da política de leitura e interpretação do conteúdo como HTML.
- `TASK-004` — Componentes: solução de testes, gates Spectro e diff da feature. Concluir com evidências dos critérios de aceite, gates e revisão de segurança, incluindo auditoria, diagnósticos, dependências e autorização. Registrar falhas ambientais ou verificações pendentes. Riscos de testar apenas com InMemory e de divergência entre os limiares de cobertura documentados e executados.

## Regras de execução

- Executar a sequência após aprovação humana do plano e registrar evidências por tarefa.
- Manter a escrita restrita à entidade e à persistência e a leitura de interface restrita aos detalhes do pedido.

## Progresso

- `TASK-001` — `Customer.cs` e `CustomerTests.cs`. O teste inicialmente falhou na compilação pela ausência do campo. Após a implementação, os três casos passaram com `dotnet test --no-restore --filter FullyQualifiedName~CustomerTests`.
- `TASK-002` — contrato e repositório de clientes, repositório de pedidos, mapeamento EF, migração `AddCustomerAddress`, snapshot, auditoria do `AppDbContext` e `PersistenceRepositoryTests`. Os 35 testes filtrados de domínio, persistência e operações manuais passaram. Em PostgreSQL 16 isolado, foram aplicados os scripts até `AddStockMovementOrderLink`, inseridos um cliente e um pedido vinculados e aplicado o script `AddCustomerAddress`. A consulta por junção confirmou a identidade, os dados de contato, o vínculo e o endereço nulo.
- `TASK-003` — `OrderQueryService`, `OrderDetailViewModel`, `Details.cshtml`, `OrderDetailsPage.razor` e `OrdersAndProductionQueryTests`. O teste da exibição falhou antes da projeção do endereço. Após a implementação, os 14 testes HTTP filtrados passaram, incluindo conteúdo codificado e acesso proibido.
- `TASK-004` — Testes adicionais em `CustomerTests`, `PersistenceRepositoryTests` e `OrdersAndProductionQueryTests` cobrem validação, cache, auditoria de exclusão e a leitura HTTP com contato e desconto. Os quatro gates passaram com 447 testes e 75,15% de cobertura global de branches, acima dos 75% da constituição. Evidências e revisão de segurança em `verification.md`.
