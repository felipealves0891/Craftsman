<!-- spectro-managed: true -->
# Especificação: Endereço do cliente no pedido manual

## Problema e objetivo

- Problema: os formulários de pedido manual permitem informar nome, telefone e e-mail do cliente, mas não permitem informar seu endereço.
- Objetivo: permitir que o operador informe o endereço do cliente durante a criação ou edição de um pedido manual e que esse dado siga as regras existentes de persistência do endereço no cadastro do cliente.

## Escopo

### Incluído

- Campo de endereço na seção **Cliente** dos formulários de criação e edição de pedido manual.
- Envio do endereço junto com os dados do pedido manual.
- Persistência do endereço no cliente associado ao pedido, respeitando a identificação atual do cliente por nome normalizado e as regras de atualização/omissão já definidas para endereço.
- Preservação do valor digitado quando o formulário retornar com erros de validação.

### Excluído

- Criar um endereço de entrega independente no pedido ou no envio.
- Alterar a tela de detalhes do pedido, que já tem requisito próprio para exibir o endereço do cliente.
- Alterar a tela de cadastro/edição de clientes ou a origem de pedidos integrados.
- Preenchimento automático de telefone, e-mail ou outros dados ao selecionar um cliente existente.

## Requisitos

### Requisitos funcionais

- `FR-001`: Os formulários de criação e edição de pedido manual devem oferecer um campo de endereço na seção **Cliente**. O campo deve aceitar texto livre e ser opcional, em conformidade com o cadastro de cliente existente.
- `FR-002`: Ao criar um pedido manual com endereço informado para um cliente novo, o sistema deve associar o endereço ao cadastro do cliente criado e permitir sua recuperação posterior.
- `FR-003`: Quando o pedido manual identificar um cliente existente pelo nome normalizado e receber endereço informado, o valor deve atualizar o endereço do cadastro associado. Se o endereço for omitido ou estiver vazio, o endereço já cadastrado deve ser preservado.
- `FR-004`: Se um formulário de criação ou edição retornar por erro de validação, o valor de endereço submetido deve continuar disponível no formulário reapresentado.
- `FR-005`: Ao abrir a edição de um pedido manual com cliente que possui endereço, o formulário deve apresentar o endereço atualmente cadastrado.
- `FR-006`: Se o endereço estiver preenchido e o nome do cliente estiver vazio, a submissão deve ser rejeitada com mensagem de validação; informar o nome permite associar o endereço ao cadastro de cliente.

### Requisitos não funcionais

- `NFR-001`: O endereço é dado pessoal de contato; não deve ser incluído em logs ou mensagens de diagnóstico.
- `NFR-002`: O endereço deve ser tratado como texto livre e renderizado com codificação segura de saída. A inclusão do campo deve manter a proteção de autorização e antiforgery já aplicada ao formulário.

### Restrições

- `CON-001`: A identidade do cliente permanece baseada no nome normalizado, conforme o fluxo atual de pedidos manuais.
- `CON-002`: O endereço informado pertence ao cadastro do cliente; não deve criar um novo endereço de entrega específico do pedido.
- `CON-003`: A omissão do endereço em uma atualização não deve apagar o valor já cadastrado, conforme a regra estabelecida na feature `add-customer-address`.

## Critérios de aceite

- `AC-001` (`FR-001`): Dado o formulário de criação ou edição de pedido manual, quando a seção **Cliente** for exibida, então haverá um campo identificável como endereço e será possível enviar o formulário sem preenchê-lo.
- `AC-007` (`FR-005`): Dado um pedido manual vinculado a cliente com endereço cadastrado, quando o usuário abrir a edição do pedido, então o campo endereço exibirá o valor cadastrado.
- `AC-002` (`FR-002`): Dado um cliente novo com nome e endereço informados, quando o pedido manual for criado e o cliente for consultado posteriormente, então o endereço estará associado ao mesmo cliente.
- `AC-003` (`FR-003`, `CON-003`): Dado um cliente já cadastrado com o mesmo nome normalizado, quando a criação ou edição do pedido manual informar outro endereço, então o cadastro do cliente conterá o endereço informado. Se o novo pedido omitir o endereço, então o endereço previamente cadastrado permanecerá.
- `AC-004` (`FR-004`): Dado um formulário de criação ou edição com endereço preenchido, quando a submissão retornar por erro de validação, então o campo reapresentará o valor submetido.
- `AC-005` (`NFR-001`): Dado um pedido manual criado ou editado com endereço, quando a operação for registrada ou falhar, então o texto do endereço não aparecerá nos logs nem nas mensagens de diagnóstico.
- `AC-006` (`NFR-002`): Dado um endereço contendo caracteres com significado em HTML, quando o formulário for reapresentado, então o valor será renderizado como texto e o POST continuará protegido pelas autorizações e antiforgery existentes.
- `AC-008` (`FR-006`): Dado um formulário com endereço preenchido e nome do cliente vazio, quando for submetido, então a operação será rejeitada com mensagem de validação e nenhum endereço sem vínculo será salvo.

## Riscos, dependências e perguntas abertas

- Dependência: a entidade de domínio `Customer` e a persistência já possuem um campo opcional `Address`; a feature `add-customer-address` define texto livre e preservação do valor quando a atualização omite o campo.
- Dependência: o serviço de pedido manual resolve clientes por nome normalizado e atualiza dados de contato; o fluxo deverá manter consistência com a regra de atualização de endereço existente.
- Risco: os controllers registram os dados da operação; a implementação deve manter o endereço fora dos logs.
- Risco: a feature anterior estabeleceu endereço como texto livre sem limite de negócio confirmado; esta especificação não inventa um limite de caracteres.

Revisão de segurança: parcial
Escopo revisado: formulário `ManualOrderCreatePage`, modelo `ManualOrderInputModel`, `ManualOrdersController.Create`, resolução de cliente em `ManualOrderService` e regras existentes em `add-customer-address`.
Verificações executadas: inspeção estática dos campos atuais, da associação por nome normalizado, da proteção antiforgery e do uso do endereço no domínio; nenhum teste, scanner de segredos ou gate foi executado nesta etapa de especificação.
Achados: há risco de inclusão do endereço em logs porque a criação manual registra o objeto de entrada; a especificação exige evitar esse vazamento.
Riscos residuais / limitações: não foi executado comportamento em runtime; não há pergunta bloqueante em aberto.
