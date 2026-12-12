<!-- spectro-managed: true -->
# Especificação: Exibir cliente na lista de envios

## Problema e objetivo

- Problema: na tela Execução > Envios (`/Shipments`), a coluna `Pedido` exibe o identificador interno do pedido (GUID), o que dificulta reconhecer a quem pertence o envio ao atualizar seu status.
- Objetivo: substituir essa coluna por `Cliente` e exibir nela o nome do cliente associado ao pedido.

## Escopo

### Incluído

- Substituir o cabeçalho `Pedido` por `Cliente` na tabela de envios.
- Exibir o nome do cliente do pedido correspondente em cada linha.

### Excluído

- Alterar outras colunas, filtros, ações, estados ou regras de atualização de status da tela.
- Alterar cadastro de clientes, dados do pedido ou persistência.
- Alterar outras telas que exibem pedidos ou envios.

## Requisitos

### Requisitos funcionais

- `FR-001`: A tabela de `/Shipments` deve substituir a coluna `Pedido` por uma coluna `Cliente`.
- `FR-002`: Para cada envio listado, a coluna `Cliente` deve exibir o nome do cliente associado ao pedido do envio.
- `FR-003`: Quando o pedido não possuir cliente ou o nome do cliente estiver vazio, a coluna `Cliente` deve exibir `-`.

### Requisitos não funcionais

- `NFR-001`: A alteração deve preservar a legibilidade da tabela e as ações existentes para atualizar o status do envio.

### Restrições

- `CON-001`: A mudança deve ficar restrita à apresentação e aos dados necessários para identificar o cliente na listagem de envios.
- `CON-002`: O identificador do envio usado pelas ações de status deve continuar associado à respectiva linha.

## Critérios de aceite

- `AC-001` (`FR-001`): Dada a tela `/Shipments`, quando a tabela for exibida, então o cabeçalho `Pedido` não estará presente e haverá o cabeçalho `Cliente`.
- `AC-002` (`FR-002`): Dado um envio cujo pedido tenha cliente com nome cadastrado, quando sua linha for exibida, então a coluna `Cliente` mostrará esse nome em vez do GUID do pedido.
- `AC-003` (`FR-003`): Dado um envio cujo pedido não possua cliente ou cujo nome esteja vazio, quando sua linha for exibida, então a coluna `Cliente` mostrará `-`.
- `AC-004` (`NFR-001`, `CON-002`): Dada a tabela de envios, após a alteração as ações de atualização de status continuarão disponíveis e vinculadas ao envio correto.

## Riscos, dependências e perguntas abertas

- Dependência: os dados do pedido e do cliente associados a cada envio precisam estar disponíveis à listagem.
- Decisão `Q-001` registrada em `clarifications.md`: exibir `-` quando o cliente estiver ausente ou sem nome, conforme convenção existente na listagem de pedidos.
