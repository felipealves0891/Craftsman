<!-- spectro-managed: true -->
# Tarefas: Identificadores legíveis na produção do detalhe do pedido

| ID | Tarefa | Requisito | Critério de aceite | Dependências | Status |
|---|---|---|---|---|---|
| `TASK-001` | Projetar o nome de produto para as tarefas do pedido usando consulta focada por IDs; retornar texto vazio sem instanciar `Product` para que a camada de apresentação aplique o fallback pelo ID. | `FR-002`, `NFR-001`, `CON-001` | `AC-002` | Nenhuma | completed |
| `TASK-002` | Mostrar o prefixo de oito caracteres do ID da tarefa e o nome/fallback do produto, mantendo o GUID completo nas ações. | `FR-001`, `FR-002`, `FR-003`, `CON-002` | `AC-001`, `AC-002`, `AC-003` | `TASK-001` | completed |
| `TASK-003` | Cobrir projeção, fallback para produto ausente/nome vazio, truncamento visível, ID integral nas ações e manutenção das demais colunas e controles. | `FR-001`–`FR-004`, `NFR-001` | `AC-001`–`AC-004` | `TASK-001`, `TASK-002` | completed |
| `TASK-REV-001` | Resolver `FINDING-001` com projeção de nomes por IDs e teste de produto persistido com nome vazio. | `FR-002` | `AC-002` | `TASK-001` | completed |
| `TASK-REV-002` | Sincronizar a seção de progresso com os estados atuais das tarefas. | Consistência de artefatos | — | Nenhuma | completed |

## Regras de execução

- Alterar somente a consulta/modelo de apresentação, componente e testes correspondentes.
- Não modificar esquema, dados persistidos, identificadores de domínio, regras de produção ou ações disponíveis.
- Não relaxar a validação de nome obrigatório em `Product`; a leitura focada trata o texto persistido vazio apenas para apresentação.
- Gates obrigatórios passaram sobre a revisão commitada; consultar o relatório Spectro e as evidências associados.

## Progresso

- Concluídas: `TASK-001`, `TASK-002`, `TASK-003`, `TASK-REV-001`, `TASK-REV-002`
- Bloqueadas: nenhuma

## Evidências de execução

- Build `dotnet build Craftsman.slnx --no-restore --warnaserror -v minimal`: passou, 0 avisos e 0 erros.
- Testes direcionados após a remediação: 20 passaram.
- Suíte completa `dotnet test Craftsman.slnx --no-restore --no-build`: 451 passaram.
- `dotnet list package --vulnerable`: nenhum pacote vulnerável reportado nos quatro projetos.
- Runner Spectro `gate-20261206T232448Z`: resultado `passed` nos quatro gates obrigatórios (build, test, security, coverage).
- Cobertura: linha 90,79% (mínimo 85%), branch 75,20% (mínimo 60%), linhas novas 100,00% (mínimo 90%) e branches novas 100,00% (mínimo 85%).
- Relatório: `.spectro/features/order-details-production-readable-identifiers/gates.json`; evidências: `.spectro/features/order-details-production-readable-identifiers/outputs/gate-20261206T232448Z/evidence/`.


