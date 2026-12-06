<!-- spectro-managed: true -->
# Verificação de `add-customer-address`

## Gates e cobertura

A execução `gate-20261206T173041Z` usou uma cópia Git limpa, com os 17 arquivos de código e testes alterados ou novos conferidos por SHA-256 contra o workspace. O commit `ff90131921a9847c01e411ce94406723f0ebdf9b` existe na cópia. O build com avisos tratados como erros, os 447 testes, a verificação de dependências e o gate de cobertura passaram. O hash de `tasks.md` no relatório corresponde ao arquivo antes do registro deste resultado.

| Cobertura | Feature | Base `develop` | Mínimo configurado | Mínimo da constituição |
|---|---:|---:|---:|---:|
| Linhas globais | 90,77% | 88,68% | 85% | 90% |
| Branches globais | 75,15% | 74,19% | 60% | 75% |
| Linhas novas | 100% | — | 90% | 90% |
| Branches novos | 100% | — | 85% | 85% |

A execução inicial no workspace foi barrada pelo requisito de árvore limpa e está invalidada. As medições intermediárias de 74,65% e 74,95% de branches motivaram testes adicionais de domínio, persistência e HTTP. O resultado final atende aos limiares da constituição e da configuração executável. A configuração de cobertura permanece versionada conforme o plano.

## Revisão de segurança

Revisão concluída no escopo da feature. A escrita ocorre pelo repositório, dentro da unidade de trabalho do EF. A atualização explícita grava a coluna do endereço, e a edição de contato preserva o valor persistido mesmo a partir de uma leitura anterior. O acesso HTTP segue a política `Read` dos detalhes do pedido. Os testes verificam a resposta proibida para um usuário sem essa permissão, a localização do endereço no bloco Cliente e a codificação HTML pelo Razor.

A auditoria preserva ação e identificador do cliente e omite a propriedade `Address` dos JSONs anterior e posterior. Os testes cobrem a criação, a alteração do endereço e a edição de contato. A revisão estática verificou o uso de parâmetros pelo EF, a configuração do provedor e a mensagem de cliente inexistente. A busca por padrões de credenciais no diff não encontrou ocorrências e o NuGet não reportou vulnerabilidades diretas ou transitivas. A busca foi limitada a padrões estáticos, sem scanner dedicado.

Nenhum achado de segurança foi identificado no escopo revisado. A revisão de diagnósticos usa a configuração versionada. A migração foi aplicada em PostgreSQL 16 isolado e validada com dados sintéticos. A reversão remove a coluna e descarta os endereços gravados.
