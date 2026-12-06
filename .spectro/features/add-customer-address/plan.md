<!-- spectro-managed: true -->
# Plano — Endereço do cliente

## Contexto e objetivo técnico

O repositório de clientes já persiste dados de contato e o `OrderRepository` já carrega a navegação `Customer` na consulta do pedido. Cada repositório materializa `Customer` separadamente. A tela passa por `OrderQueryService`, `OrderDetailViewModel`, `Details.cshtml` e `OrderDetailsPage.razor`, sob a política de leitura de `OrdersController`. A clarificação está concluída e autoriza a exibição no bloco **Cliente**.

## Solução proposta

- Acrescentar `Customer.Address` como texto opcional e receber o valor em parâmetro opcional posterior a `createdAt`, preservando as chamadas existentes. Tratar texto em branco como ausência na criação, de acordo com os demais contatos, e preservar os caracteres do conteúdo.
- Mapear `CustomerEntity.Address` para a coluna anulável `customers.address` do tipo PostgreSQL `text`, sem valor padrão nem preenchimento retroativo. Gerar a migração e o snapshot pela CLI `dotnet ef migrations add AddCustomerAddress --project src/Infra/Craftsman.Infra.csproj`.
- Preencher o endereço na inserção e na materialização dos dois repositórios. Propor uma operação interna explícita de atualização de endereço por identificador no contrato `ICustomerRepository` e na implementação, usando o fluxo atual de unidade de trabalho e cancelamento. Reaproveitar o tratamento de cliente inexistente e a invalidação do cache de clientes. O fluxo atual de atualização de contato deve escrever apenas os campos de contato existentes, preservando o endereço mesmo quando o cliente tiver sido lido antes de outra gravação de endereço. Atualizações explícitas concorrentes do endereço seguem o comportamento atual de última gravação efetivada, sem nova política de concorrência.
- Projetar o endereço do cliente vinculado no modelo de detalhes e passá-lo à seção **Cliente**. Usar a codificação padrão do Razor e renderizar a linha somente quando houver valor. A consulta já traz o cliente na mesma carga. Preservar a política de acesso e o escopo HTTP existentes.
- A auditoria do `AppDbContext` inclui propriedades da entidade nos JSONs anterior e posterior. Filtrar ou redigir especificamente o valor de `CustomerEntity.Address` na fronteira de auditoria, preservando o registro da operação. Verificar também mensagens de erro e configuração de logging para manter o texto fora dos diagnósticos.

## Arquitetura e contratos

- Alterar os modelos de domínio e persistência, o mapeamento EF, os repositórios de clientes e pedidos, a projeção de detalhes e a view e o componente correspondentes.
- Revisar a captura de auditoria no `AppDbContext` e o mecanismo de `AuditJsonRedactor` para aplicar redação restrita ao novo dado. Preservar o registro da operação com identificador e ação.
- Criar somente os artefatos de migração e testes necessários. Nenhuma dependência, endpoint ou formulário adicional é necessário. Os projetos inspecionados usam `net10.0`.

## Alternativas consideradas

- Atualização explícita do endereço foi escolhida porque a atualização geral de contato recebe um estado que pode estar desatualizado. A separação permite que as duas gravações atinjam colunas diferentes.
- Uma coluna de texto atende ao formato aprovado e mantém o valor junto ao cliente. O vínculo existente permite obter o endereço nos detalhes do pedido.

## Riscos e compatibilidade

- Aplicar a migração antes de disponibilizar a versão que consulta a coluna. Validar a atualização em PostgreSQL a partir do esquema anterior, com cliente e pedido vinculados. Uma reversão de esquema que remova a coluna descarta endereços já gravados.
- Validar o fluxo entre contextos independentes e o cenário de atualização do contato baseada em leitura anterior a uma gravação do endereço.
- Exercitar a auditoria na criação e alteração de endereço e na edição de outros campos, pois a auditoria inclui valores de propriedades não alteradas.
- O provedor EF InMemory usado em testes existentes cobre o fluxo da aplicação, enquanto o efeito real da migração exige PostgreSQL de teste isolado. Registrar a limitação se esse ambiente estiver indisponível.

## Estratégia de testes

- Seguir ciclos Red → Green → Refactor para o domínio, a persistência e os detalhes HTTP. Reutilizar os padrões de `PersistenceRepositoryTests`, `ManualOperationsTests` e `OrdersAndProductionQueryTests`, com dados sintéticos.
- Validar criação com e sem endereço, leitura em novo contexto, atualização explícita, preservação na atualização de contatos e migração de cadastro e pedido existentes.
- Validar GET dos detalhes para usuário com política de leitura, usuário sem acesso e pedidos com e sem endereço ou vínculo. Verificar que caracteres especiais são codificados e que o endereço não é emitido na auditoria.
- Executar os gates de build com warnings como erros, testes, vulnerabilidades e cobertura conforme `.spectro/config.yaml`. A configuração executável e a constituição divergem nos limiares de cobertura global. Registrar a divergência na execução e manter a configuração versionada.

## Rastreabilidade

| Requisito | Critério ou verificação | Tarefas |
|---|---|---|
| `FR-001` | `AC-001`, `AC-003`, `AC-006` | `TASK-001`, `TASK-002` |
| `FR-002` | `AC-001`, `AC-002`, `AC-006` | `TASK-001`, `TASK-002` |
| `FR-003` | `AC-004`, `AC-005` | `TASK-003` |
| `NFR-001` | `AC-003`, teste de migração PostgreSQL com pedido vinculado | `TASK-002` |
| `NFR-002` | Teste de auditoria e revisão de logs e erros | `TASK-002`, `TASK-004` |
| `NFR-003` | `AC-004` e teste HTTP de acesso negado | `TASK-003` |
| `CON-001` | Revisão das dependências e do mapeamento | `TASK-001`, `TASK-002` |
| `CON-002` | `AC-003` e regressão da resolução por nome normalizado | `TASK-002` |

## Aprovação

Plano aprovado pelo solicitante em 06/12/2026. A conclusão da feature também passa por aprovação humana após implementação e verificação.
