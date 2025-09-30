using Avalonia.Controls;
using calculadora; // sua biblioteca
using System;

namespace CalculadoraUI
{
  public partial class MainWindow : Window
  {
    private int _valorAtual = 0;
    private string _operacao = "";
    private bool _limpar = false;

    public MainWindow()
    {
      InitializeComponent();
    }

    private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
      if (sender is Button btn)
      {
        if (_limpar)
        {
          Display.Text = "";
          _limpar = false;
        }
        Display.Text += btn.Content?.ToString();
      }
    }

    private void Operation_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
      if (int.TryParse(Display.Text, out int valor))
      {
        _valorAtual = valor;
        if (sender is Button btn)
          _operacao = btn.Content?.ToString() ?? "";
        _limpar = true;
      }
    }

    private void Equals_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
      if (int.TryParse(Display.Text, out int valor))
      {
        double resultado = _valorAtual;

        switch (_operacao)
        {
          case "+": resultado = Calculadora.Somar(_valorAtual, valor); break;
          case "-": resultado = Calculadora.Subtrair(_valorAtual, valor); break;
          case "*": resultado = Calculadora.Multiplicar(_valorAtual, valor); break;
          case "/": resultado = Calculadora.Dividir(_valorAtual, valor); break;
        }

        Display.Text = resultado.ToString();
        _limpar = true;
      }
    }

    private void Fatorial_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
      if (int.TryParse(Display.Text, out int valor))
      {
        if (valor < 0)
        {
          Display.Text = "Erro";
          return;
        }

        int resultado = Calculadora.Fatorial(valor);
        Display.Text = resultado.ToString();
        _limpar = true;
      }
    }

    private void Primo_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
      if (int.TryParse(Display.Text, out int valor))
      {
        bool primo = Calculadora.EPrimo(valor);
        Display.Text = primo ? "É primo" : "Não é primo";
        _limpar = true;
      }
    }

    // 🔹 Botão C (Clear)
    private void Clear_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
      Display.Text = "";
      _valorAtual = 0;
      _operacao = "";
      _limpar = false;
    }

    // 🔹 Botão ⌫ (Backspace)
    private void Backspace_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
      if (!string.IsNullOrEmpty(Display.Text))
      {
        Display.Text = Display.Text.Substring(0, Display.Text.Length - 1);
      }
    }
  }
}
