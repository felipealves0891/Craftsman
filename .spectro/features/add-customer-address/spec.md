<!-- spectro-managed: true -->
# Especificação — Endereço do cliente

## Problema e objetivo

O cadastro de clientes de Vendas registra nome, telefone e e-mail. A entidade `Customer` e a tabela `customers` precisam armazenar também o endereço para que o operador possa consultá-lo no bloco **Cliente** dos detalhes do pedido.

## Escopo

### Incluído

- Campo opcional de texto livre no cadastro do cliente, com gravação, atualização e leitura na persistência de clientes.
- Exibição do endereço cadastrado no bloco **Cliente** da tela de detalhes do pedido.
- Compatibilidade com clientes e pedidos já persistidos.

### Excluído

- Campos de endereço nos formulários de pedido manual, endereço de entrega do pedido, integrações externas e preenchimento em massa.

## Requisitos

### Requisitos funcionais

- `FR-001` — O cadastro deve admitir um endereço opcional em um único campo de texto livre, associado ao identificador do cliente. Clientes novos e existentes podem ficar sem endereço.
- `FR-002` — Ao salvar um cliente com endereço informado ou atualizar explicitamente o endereço, o sistema deve persistir o valor e devolvê-lo ao recuperar o cadastro. Uma atualização que omita o endereço deve preservar o valor já gravado.
- `FR-003` — O bloco **Cliente** dos detalhes do pedido deve mostrar o endereço cadastrado do cliente vinculado quando houver valor. Para pedidos sem cliente vinculado ou com cliente sem endereço, o bloco deve ser exibido sem linha de endereço.

### Requisitos não funcionais

- `NFR-001` — A evolução da persistência deve preservar a identidade e os dados já gravados dos clientes existentes.
- `NFR-002` — O valor do endereço deve ficar fora dos logs e das mensagens de diagnóstico.
- `NFR-003` — Renderizar o endereço como texto e restringir sua exibição a quem já tem acesso aos detalhes do pedido.

### Restrições

- `CON-001` — Preservar a fronteira entre o domínio de Vendas e a persistência PostgreSQL, conforme a constituição do projeto.
- `CON-002` — Preservar a identificação de clientes por nome normalizado no fluxo atual.

## Critérios de aceite

- `AC-001` (`FR-001`, `FR-002`) — Dado um cliente novo com endereço em texto livre, quando o cadastro for gravado e recuperado em uma nova sessão de persistência, então o endereço deve ser recuperado para o mesmo identificador.
- `AC-002` (`FR-002`) — Dado um cliente já gravado, quando seu endereço for explicitamente alterado e o cadastro for recuperado em uma nova sessão de persistência, então a leitura deve retornar o endereço atualizado.
- `AC-003` (`FR-001`, `NFR-001`, `CON-002`) — Dado um cliente gravado antes da mudança, quando a evolução da persistência for aplicada, então o cadastro deve continuar acessível com a mesma identidade e os mesmos dados existentes e com o endereço ausente.
- `AC-004` (`FR-003`, `NFR-003`) — Dado um pedido vinculado a um cliente com endereço gravado, quando um operador com acesso abrir os detalhes do pedido, então o endereço deve aparecer como texto dentro do bloco **Cliente**, inclusive quando contiver caracteres com significado em HTML.
- `AC-005` (`FR-003`) — Dado um pedido sem cliente vinculado ou com cliente sem endereço, quando um operador abrir os detalhes, então o bloco **Cliente** deve carregar sem linha de endereço.
- `AC-006` (`FR-001`, `FR-002`) — Ao criar um cliente sem endereço, o cadastro deve ser gravado com endereço ausente. Ao atualizar outros dados de um cliente com endereço sem informar alteração nesse campo, o endereço gravado deve ser preservado.

## Riscos, dependências e premissas

- A leitura e a escrita dependem da evolução compatível do armazenamento de clientes.
- O texto livre não tem formato postal nem limite de negócio confirmado. O limite sugerido de 500 caracteres ficou sem aprovação.
- Preservar o valor quando omitido é uma premissa de compatibilidade com o pedido manual atual. Esta entrega não exige uma operação de remoção explícita de endereço.
