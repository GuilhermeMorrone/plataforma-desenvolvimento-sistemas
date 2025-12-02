API de Alunos – Plataforma de Desenvolvimento de Sistemas
Descrição

API REST em ASP.NET Core para gerenciar alunos de uma universidade.
Permite CRUD completo com validações, DTOs e documentação Swagger.

Endpoints
Método	Rota	Descrição
GET	/api/alunos	Lista todos os alunos
GET	/api/alunos/{id}	Consulta aluno por ID
POST	/api/alunos	Cria novo aluno (DTO)
PUT	/api/alunos/{id}	Atualiza aluno existente (DTO)
DELETE	/api/alunos/{id}	Remove aluno
Tecnologias

ASP.NET Core 10

Entity Framework Core (InMemory)

Swagger / OpenAPI

DTOs e DataAnnotations para validação

Executando a API

Clone o repositório:

git clone https://github.com/GuilhermeMorrone/plataforma-desenvolvimento-sistemas.git


Abra no Visual Studio ou VS Code.

Execute a aplicação (F5 no VS ou dotnet run).

Acesse Swagger para testar:

http://localhost:5084/swagger

Observações

Dados temporários: banco em memória, os registros desaparecem ao reiniciar.

DTOs usados para entrada em POST e PUT.

Validações automáticas garantem campos obrigatórios e formato de email.
