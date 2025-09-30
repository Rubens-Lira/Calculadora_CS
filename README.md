# 🧮 Calculadora em Avalonia

Este é um projeto de **calculadora com interface gráfica** feito em **C#** utilizando o framework **Avalonia UI**, compatível com **Linux, Windows e macOS**.  
O projeto inclui operações básicas, além de funções extras como **fatorial** e **verificação de número primo**.

---

## 🚀 Requisitos

Antes de rodar o projeto, instale os seguintes pacotes:

### 1. Instalar o .NET SDK
No Linux (Ubuntu/Debian):

```bash
sudo apt update
sudo apt install -y dotnet-sdk-8.0
```

Verifique se foi instalado corretamente:

```bash
dotnet --version
```

> Recomendado usar a versão **.NET 8.0 LTS**.

---

### 2. Dependências gráficas
O Avalonia precisa de algumas bibliotecas gráficas para funcionar no Linux:

```bash
sudo apt install -y libgtk-3-dev libwebkit2gtk-4.1-dev libx11-dev libx11-xcb-dev libxcb-render0-dev libxcb-shape0-dev libxcb-xfixes0-dev
```

---

## ▶️ Como rodar o projeto

Clone o repositório e entre na pasta:

```bash
git clone https://github.com/Rubens-Lira/CalculadoraUI.git
cd CalculadoraUI
```

Restaure as dependências e execute:

```bash
dotnet restore
dotnet run
```

---

## 💻 Recomendação de Editor

- [Visual Studio Code](https://code.visualstudio.com/) com extensões:
  - **C# Dev Kit**
  - **Avalonia for Visual Studio Code**
- Ou [JetBrains Rider](https://www.jetbrains.com/rider/), com suporte nativo a Avalonia.

---

## 📜 Licença
Este projeto é distribuído sob a licença MIT. Sinta-se livre para usar e modificar.
