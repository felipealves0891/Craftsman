<!-- spectro-managed: true -->
# Tarefas: Paginação e filtros na lista de produtos

| ID | Tarefa | Requisito | Critério de aceite | Dependências | Componentes | Conclusão verificável | Testes esperados | Risco |
|---|---|---|---|---|---|---|---|---|
| `TASK-001` | Implementar filtragem, ordenação determinística, contagem e cálculo de página no serviço de catálogo, incluindo normalização de tamanho/status/página e modelo de resultado paginado. | `FR-003`, `FR-004`, `FR-005`, `CON-001`, `CON-002` | `AC-003`, `AC-004`, `AC-005`, `AC-006` | Nenhuma | `src/App/Services/ProductCatalogAppService.cs`; `src/App/Models/ManualCatalogModels.cs` ou modelo App dedicado; `tests/Craftsman.Tests/ProductCatalog/ProductCatalogAppServiceTests.cs` | O serviço retorna apenas linhas correspondentes, em ordem estável, respeita tamanhos permitidos e ajusta página aos limites descritos; sem mudanças em domínio/persistência. | Busca parcial e case-insensitive; distinção de acentos; status Ativo/Inativo/Todos; página intermediária, última e vazia; entrada de tamanho inválida. | Coleção integral é materializada antes da paginação; acompanhar se o catálogo crescer. |
| `TASK-002` | Adaptar `ProductsController.Index` para receber parâmetros GET, usar o resultado paginado do serviço e entregar o modelo consolidado à view. | `FR-001`, `FR-002`, `FR-005`, `CON-001` | `AC-001`, `AC-002`, `AC-006` | `TASK-001` | `src/App/Controllers/ProductsController.cs`; `tests/Craftsman.Tests/ProductCatalog/ProductsControllerTests.cs` | A rota permanece protegida por `ApplicationPolicies.Read`; parâmetros válidos são refletidos no modelo e entradas fora dos limites são normalizadas conforme o plano. | Index com defaults e parâmetros; página fora de faixa; tamanho e status inválidos; cancelamento propagado. | Manter assinatura compatível com a rota e não alterar autorização existente. |
| `TASK-003` | Adicionar controles GET para nome, status e tamanho de página e navegação Anterior/Próxima, passando estado e metadados para `ProductsIndexPage`. | `FR-001`, `FR-002`, `FR-004`, `FR-005`, `NFR-001`, `CON-001` | `AC-001`, `AC-002`, `AC-004`, `AC-005`, `AC-006` | `TASK-001`, `TASK-002` | `src/App/Views/Products/Index.cshtml`; `src/App/Components/Products/ProductsIndexPage.razor`; testes de view/componente | Os controles funcionam por requisição GET em renderização estática; links mantêm nome, status e tamanho; navegação fica indisponível nos limites; linhas e ações atuais continuam presentes. | Renderização de filtros selecionados, options, links com query, estados de início/fim, estado vazio filtrado e preservação de ações. | Não introduzir dependência de interatividade cliente ou quebrar o contrato estático do componente. |
| `TASK-004` | Fazer revisão integrada de regressões e segurança da listagem e executar validações/gates da feature. | Todos; especialmente `NFR-001`, `CON-001` | `AC-001` a `AC-006` | `TASK-001`, `TASK-002`, `TASK-003` | Controllers, serviço, view, componente e testes de produto/UI | Fluxo completo atende aos critérios, nenhuma alteração fora do escopo, resultados dos gates registrados e revisão de segurança documentada conforme as regras do projeto. | `dotnet test Craftsman.slnx`; build, segurança de pacotes e cobertura conforme `.spectro/config.yaml`; revisão de HTML codificado, validação de query e autorização. | Não declarar gates aprovados sem execução; tratar regressões e achados altos/críticos antes de concluir. |

## Regras de execução

- Implementar em ordem de dependência: `TASK-001` → `TASK-002` → `TASK-003` → `TASK-004`.
- Não alterar esquema, entidades de domínio, repositório, outras listagens ou políticas de autorização sem evidência de necessidade e atualização aprovada de escopo.
- Respeitar as decisões em `spec.md` e `clarifications.md`: busca parcial case-insensitive e sensível a acentos; tamanhos 5/10/25/50/100 com padrão 10; preservar página válida e ajustar ao último índice válido quando necessário.
- A execução de testes e gates pertence à implementação; nenhuma validação foi executada durante o planejamento.

## Progresso

- Concluídas: `TASK-001`, `TASK-002`, `TASK-003`, `TASK-004`.
- Bloqueadas: nenhuma.

## Validação executada

- Testes focados: `dotnet test tests/Craftsman.Tests/Craftsman.Tests.csproj --no-restore --filter "FullyQualifiedName~ProductCatalogAppServiceTests|FullyQualifiedName~ProductsControllerTests|FullyQualifiedName~CatalogAndFinanceComponentTests"` — 37 aprovados.
- Suíte completa: `dotnet test Craftsman.slnx --no-restore` — 464 aprovados.
- Build: `dotnet build --no-restore --warnaserror -v minimal` — sucesso, 0 avisos e 0 erros.
- Segurança de pacotes: `dotnet list package --vulnerable` — nenhum pacote vulnerável identificado nas fontes consultadas.
- Cobertura: gate executado com `-AllowDirtyTree`; total 91,02% linhas e 75,85% branches (passou). Cobertura de código novo ficou N/A, pois o gate calcula linhas alteradas somente a partir de diffs commitados; a lógica nova foi exercitada pelos testes de serviço/controller/componente.
- Revisão manual de segurança: entrada GET limitada por allowlist de tamanhos e status canônicos; nome tratado como texto e comparado em memória, sem SQL dinâmico; valores da UI renderizados pelo Razor e query dos links codificada; política `ApplicationPolicies.Read` preservada. Scanner dedicado de segredos não foi executado.
- Risco residual: a lista inteira, incluindo fichas técnicas, continua sendo carregada antes de filtrar e paginar; reavaliar se medições de volume/performance indicarem necessidade.
