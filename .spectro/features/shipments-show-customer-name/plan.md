<!-- spectro-managed: true -->
# Plano: Exibir cliente na lista de envios

## Contexto e objetivo técnico

- A view MVC `Views/Shipments/Index.cshtml` converte `ShipmentListItemViewModel` em `ShipmentsIndexPage.ShipmentRow`; atualmente ambos transportam o `OrderId`, e o componente mostra esse GUID sob o cabeçalho `Pedido`.
- `ShippingAppService.ListAsync` consulta envios e `OrderQueryService.ListAsync` já fornece `CustomerName` em cada pedido. O nome é opcional, portanto a apresentação deve usar `-` quando ausente ou vazio, conforme a decisão `Q-001`.
- Objetivo técnico: enriquecer a projeção da listagem com o nome do cliente e trocar apenas a coluna identificadora visível, mantendo `Shipment.Id` e o fluxo antifalsificação/ações de atualização.

## Solução proposta

- Na consulta de listagem da aplicação, obter os pedidos com `OrderQueryService.ListAsync`, associar seus nomes aos envios por `OrderId` e produzir os itens de tela com `CustomerName`. Usar lookup por ID para associar os dados sem alterar o domínio ou a persistência.
- Adicionar `CustomerName` ao modelo de listagem de envio e à linha do componente; manter `Shipment.Id` no formulário de ações. O `OrderId` pode deixar de ser transportado pela linha se não houver outro consumidor nessa tela.
- Alterar o cabeçalho e a célula do componente para `Cliente`; normalizar nome nulo, vazio ou em branco para `-` no limite de apresentação, conforme convenção da listagem de pedidos.
- Não alterar filtros, status, rastreio, datas, ações, endpoint ou transições de domínio.

## Arquitetura e contratos

- Fluxo de dados: `ShippingAppService.ListAsync` → lista de envios + projeção existente de pedidos/clientes em `OrderQueryService` → `ShipmentListItemViewModel.CustomerName` → `Views/Shipments/Index.cshtml` → `ShipmentRow.CustomerName` → célula `Cliente`.
- Alteração interna do modelo de apresentação e do contrato de parâmetro do componente Razor. Nenhum contrato HTTP, endpoint, banco de dados ou entidade de domínio é alterado.
- Pedido ausente no resultado consultado ou cliente sem nome não deve causar falha na tela; a célula deve apresentar `-`.
- As ações continuam usando o ID do envio para postar `UpdateStatus`; o nome do cliente é somente informativo.

## Alternativas consideradas

- Persistir ou adicionar navegação de cliente ao envio: rejeitado porque nome e associação pertencem ao pedido, a consulta de pedidos já expõe o nome e a feature não requer mudança de esquema.
- Fazer consulta individual por pedido: rejeitada por produzir uma consulta por envio; usar a consulta em lote já existente e associar por ID.
- Exibir origem ou identificador externo do pedido além do nome: fora do requisito solicitado; não incluir nessa mudança.

## Riscos e compatibilidade

- A consulta existente de pedidos pode carregar mais dados que o nome necessário. O plano evita novas chamadas por envio, mas a implementação deve confirmar o custo real e reutilizar a menor projeção já disponível sem criar abstração desproporcional.
- Pedidos sem cliente são suportados pelo modelo atual; a decisão documentada determina `-` como fallback.
- A mudança remove o GUID visível da tabela conforme solicitado, mas preserva o ID do envio usado nas operações. Não há migração ou impacto em dados persistidos.

## Estratégia de testes

- Serviço de aplicação: verificar que cada envio recebe o nome do cliente do pedido correto, que clientes ausentes ou sem nome são representados conforme o contrato decidido e que a listagem permanece funcional para envio sem pedido correspondente, se esse estado puder ser construído nos testes.
- Componente `ShipmentsIndexPage`: verificar cabeçalho/célula `Cliente`, nome apresentado, fallback `-`, ausência do GUID do pedido na coluna e manutenção dos formulários/botões vinculados ao ID do envio.
- View Razor: validar o mapeamento do modelo da aplicação para `ShipmentRow.CustomerName`.
- Regressão: executar os testes focados de serviço e componente; os gates gerais pertencem à fase de implementação/gates Spectro.

## Rastreabilidade

| Requisito | Critério de aceite | Tarefa |
|---|---|---|
| `FR-001` | `AC-001` | `TASK-002` |
| `FR-002` | `AC-002` | `TASK-001`, `TASK-002` |
| `FR-003` | `AC-003` | `TASK-001`, `TASK-002` |
| `NFR-001` | `AC-004` | `TASK-002` |
| `CON-001` | `AC-001`, `AC-002`, `AC-003` | `TASK-001`, `TASK-002` |
| `CON-002` | `AC-004` | `TASK-002` |
