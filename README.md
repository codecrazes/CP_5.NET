# Gestão de Eventos Culturais 🎭

API para gerenciamento de eventos culturais, construída com **.NET**, **MongoDB** e **JWT** para autenticação.

---
## 👥 Integrantes

- Caroline Assis Silva - RM 557596  
- Enzo de Moura Silva - RM 556532  
- Luis Henrique Gomes Cardoso - RM 558883  
---

## Tecnologias 🛠️

- .NET 8 
- C#  
- MongoDB  
- JWT (JSON Web Token)  
- Swagger (para testar endpoints)  

---

## Rodando o projeto 🚀

### 1. Clone o repositório:

```bash
git clone  https://github.com/codecrazes/CP_5.NET.git
cd CP_5.NET
```
### 2. Certifique-se de que o MongoDB está rodando localmente na porta padrão 27017.

### 3. Abra o projeto no Visual Studio.

### 4. Inserindo o usuário no MongoDB 💾
Se você está rodando MongoDB localmente, abra o terminal mongosh e execute:

```bash
use GestaoEventosDB

db.Usuarios.insertOne({
  username: "admin",
  senha: "123456"
})
```

### 5. Execute o projeto:
   
```bash
Dotnet run
```
   
### 6.  Acesse o Swagger para testar os endpoints:
🌐 http://localhost:5097/swagger/index.html

### Usuário de teste 👤

Usuário: admin

Senha: 123456

### Testando a API 🔧

🔹 Insira o usuário no MongoDB (como mostrado acima).

🔹 Use o JSON de login no Swagger.

🔹 Copie o token JWT gerado.

🔹 Clique em Authorize no Swagger e cole o token com o prefixo Bearer:

```bash
Bearer {seu_token_aqui}
```







   
