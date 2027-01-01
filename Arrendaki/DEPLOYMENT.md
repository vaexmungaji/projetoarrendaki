# Preparar publicação

## Requisitos

- Runtime e SDK .NET 10 compatíveis com o projeto.
- Base de dados MySQL acessível pela aplicação.
- SMTP configurado e validado; o envio atual usa `smtp.gmail.com:587`.
- HTTPS no domínio público.
- Um endereço de e-mail operacional para o SuperAdmin.

## MonsterASP.NET gratuito

O [fornecedor](https://monsterasp.net/) anuncia suporte a .NET 10 e MySQL. A página
pública do plano gratuito indica 1 site, 1 base de dados, 5 GB de armazenamento,
256 MB de RAM, tráfego e funcionalidades limitados, apenas subdomínio gratuito,
sem contas de e-mail e sem garantias; a região gratuita indicada é a Alemanha.
Isto pode servir para demonstração ou staging, mas não é uma escolha recomendada
para um SaaS público que guarda dados pessoais e comprovativos de pagamento.
Confirme com o fornecedor a persistência de ficheiros gravados pela aplicação,
os limites de SMTP de saída e as condições de backup.

## Configuração fora do repositório

Defina os valores no gestor de segredos do fornecedor ou em variáveis de ambiente.
Não coloque palavras-passe, IBAN ou cadeias de ligação no Git.

| Variável | Finalidade |
| --- | --- |
| `ASPNETCORE_ENVIRONMENT` | Definir como `Production`. |
| `AllowedHosts` | Domínios públicos, separados por ponto e vírgula; não usar `*`. |
| `ConnectionStrings__DefaultConnection` | Cadeia de ligação MySQL de produção. |
| `Email__Utilizador` | Conta SMTP usada como remetente. |
| `Email__Senha` | Credencial SMTP; para Gmail, usar uma palavra-passe de aplicação. |
| `Pagamento__Iban` | IBAN que será mostrado nos pedidos de pagamento. |
| `AdminEmail` | E-mail da conta que receberá o perfil SuperAdmin. |
| `ForwardedHeaders__KnownProxies__0` | IP confiável do proxy, se a aplicação estiver atrás de um. |

O arranque fora de Desenvolvimento valida a presença das configurações essenciais e
recusa `AllowedHosts` vazio ou abrangente. O proxy deve ser explicitamente confiável
para que o IP do cliente e o esquema HTTPS sejam interpretados corretamente.

## Dados persistentes

As fotografias são guardadas em `wwwroot/uploads` e os comprovativos em
`Privado/comprovativos`. Em alojamento com disco efémero, configure volumes
persistentes para ambos os caminhos antes de aceitar uploads. Prepare backups com
acesso restrito para comprovativos.

Configure também armazenamento persistente e protegido para as chaves do ASP.NET
Core Data Protection, partilhado entre instâncias quando houver mais de uma.

## Conformidade antes de abrir ao público

A Política de Privacidade aplica o princípio do artigo 11.º da Lei angolana
n.º 22/11: conservar dados apenas pelo tempo necessário à finalidade e depois
eliminá-los ou anonimizá-los. A lei não fornece um prazo numérico único para todas
as categorias. Defina e implemente um processo operacional de eliminação, e peça
revisão jurídica sobre notificações/autorização da Agência de Protecção de Dados,
contratos escritos com os subcontratados e transferências internacionais
(incluindo alojamento na Alemanha e o serviço Gmail).

Os Termos ainda contêm prazos distintos para desistência e reembolsos. Não abrir
ao público até um profissional habilitado confirmar o texto e os prazos aplicáveis
à Lei n.º 15/03.

## Sequência de release

1. Criar e testar a base MySQL de staging; fazer backup antes de aplicar migrações.
2. Aplicar as migrações com `dotnet ef database update` no ambiente de release.
   A aplicação não executa migrações automaticamente.
3. Confirmar que a conta indicada por `AdminEmail` existe e que recebeu o perfil
   SuperAdmin no arranque.
4. Testar registo e confirmação por e-mail, recuperação de palavra-passe, pedidos
   de visita, uploads, pagamentos, moderação e acesso negado.
5. Testar restauração do backup e persistência de fotografias/comprovativos após
   uma nova publicação.
6. Publicar apenas a configuração `Release`, sem `app.db`, `bin` ou `obj`.
