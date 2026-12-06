<!-- spectro-managed: true -->
# Especificação: Consolidar a interface no App

## Problema e objetivo

- A interface web está distribuída entre as views MVC de `src/App` e os componentes Razor e recursos estáticos de `src/UI`. A solução, o App e o Dockerfile referenciam o projeto UI. Views, testes e documentação também fazem referência ao código ou aos caminhos desse projeto.
- O objetivo é mover o conteúdo do UI para `src/App` e remover `src/UI/Craftsman.UI.csproj` da base de código. Para quem usa o Craftsman, a consolidação deve preservar a experiência e os fluxos atuais.

## Escopo

### Incluído

- Transferir os componentes Razor, os tipos auxiliares, os imports e os recursos estáticos versionados de `src/UI` para `src/App`.
- Ajustar as referências afetadas em views, solução, testes, build, publicação e documentação vigente.

### Excluído

- Redesenho da interface, novos fluxos, mudanças de regras de negócio, de esquema de dados ou de políticas de acesso.
- Migração de framework e reorganização dos projetos `Domains` e `Infra`.

## Requisitos

### Requisitos funcionais

- `FR-001` — O App deve entregar os componentes Razor, tipos auxiliares, imports e recursos estáticos versionados transferidos do UI. As telas que usam esses componentes devem preservar rotas, navegação, apresentação e comportamento existentes, incluindo formulários, validações e mensagens. As referências internas aos tipos e aos recursos podem ser ajustadas para o App.
- `FR-002` — O projeto `Craftsman.UI.csproj` deve ser removido. A solução, o App, os testes e os fluxos de build e publicação devem funcionar sem depender do projeto removido.
- `FR-003` — A documentação técnica vigente que orienta a manutenção da interface deve apontar para a localização dos arquivos no App.

### Requisitos não funcionais

- `NFR-001` — A transferência deve preservar autenticação, autorização, validação e antiforgery, bem como os limites de entrada, o tratamento de erros e o comportamento de persistência e concorrência aplicáveis aos fluxos afetados.
- `NFR-002` — A implementação deve passar pelos gates configurados no Spectro e preservar a execução dos testes que exercitam os componentes transferidos.

### Restrições

- `CON-001` — A interface deve ser incorporada ao projeto existente `src/App/Craftsman.csproj`.
- `CON-002` — Preservar o `TargetFramework` do App (`net10.0`), as imagens .NET 10 do Dockerfile e as fronteiras com `Domains` e `Infra`.

## Critérios de aceite

- `AC-001` (`FR-001`) — Dadas as telas que usam componentes provenientes do UI, quando acessadas pelas rotas existentes, então seus componentes renderizam no App e mantêm a apresentação, a navegação e as interações correspondentes. Os recursos estáticos usados pelas telas carregam tanto na execução local quanto no App publicado.
- `AC-002` (`FR-002`, `NFR-002`) — Dado um checkout da implementação, quando a solução for restaurada, compilada e testada, então as operações completam com sucesso, incluindo os testes dos componentes afetados. `Craftsman.UI.csproj` está ausente da base e da solução, e o processo dispensa qualquer referência a esse projeto.
- `AC-003` (`FR-002`) — Dado o Dockerfile atualizado, quando a imagem for construída pelo fluxo do repositório e iniciada com a configuração exigida, então o App inicia e renderiza uma página que usa um componente transferido. O build da imagem dispensa o projeto UI removido.
- `AC-004` (`FR-003`) — Dada a documentação vigente que aponta para arquivos do UI, incluindo `docs/manual_orders.md`, quando seus caminhos forem conferidos após a consolidação, então as referências correspondem aos arquivos existentes no App.
- `AC-005` (`NFR-001`) — Dadas operações afetadas que exigem autorização ou antiforgery, quando forem enviadas requisições sem a permissão exigida ou sem um token antiforgery válido, conforme aplicável, então as operações são rejeitadas sem alteração de dados. As operações autorizadas e válidas continuam aceitas conforme o comportamento anterior.

## Riscos, dependências e perguntas abertas

- A mudança de projeto pode afetar a resolução de tipos e imports Razor, além dos caminhos de recursos estáticos na saída de publicação. A validação cobre renderização, build, testes e execução da imagem.
- Os consumidores identificados incluem `Craftsman.slnx`, `Dockerfile`, views em `src/App/Views` e testes de catálogo, financeiro e produção em `tests/Craftsman.Tests`.
- A constituição Spectro menciona .NET 8. Os `.csproj` e o Dockerfile confirmam o uso de .NET 10 para esta feature. A atualização global da constituição fica fora do escopo.
- Premissa de escopo: as referências vigentes da base de código serão atualizadas quando afetadas. Registros históricos ficam fora da migração.
- As decisões estão registradas em `clarifications.md`. A especificação está pronta para planejamento, sem perguntas abertas.
