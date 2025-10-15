using System;
using System.Collections.Generic;
using System.Globalization;

class Estacionamento
{
    private readonly decimal precoInicial;
    private readonly decimal precoPorHora;
    private readonly Dictionary<string, DateTime> patio = new(StringComparer.OrdinalIgnoreCase);

    public Estacionamento(decimal precoInicial, decimal precoPorHora)
    {
        this.precoInicial = precoInicial;
        this.precoPorHora = precoPorHora;
    }

    public bool AdicionarVeiculo(string placa)
    {
        if (string.IsNullOrWhiteSpace(placa)) return false;
        placa = placa.Trim();

        if (patio.ContainsKey(placa)) return false;

        patio[placa] = DateTime.Now;
        return true;
    }

    public (bool ok, decimal total, TimeSpan permanencia) RemoverVeiculo(string placa)
    {
        if (!patio.TryGetValue(placa, out var entrada))
            return (false, 0m, TimeSpan.Zero);

        var agora = DateTime.Now;
        var permanencia = agora - entrada;

        // Arredonda horas para cima (mínimo 1h se passou do zero)
        var horas = (int)Math.Ceiling(permanencia.TotalHours);
        if (horas < 1 && permanencia.TotalMinutes > 0) horas = 1;

        var total = precoInicial + (precoPorHora * horas);

        patio.Remove(placa);
        return (true, total, permanencia);
    }

    public IReadOnlyCollection<(string placa, DateTime entrada)> Listar() 
    {
        var lista = new List<(string placa, DateTime entrada)>();
        foreach (var kv in patio)
            lista.Add((kv.Key, kv.Value));
        return lista.AsReadOnly();
    }
}

class Program
{
    static void Main()
    {
        var culture = CultureInfo.GetCultureInfo("pt-BR");

        Console.WriteLine("=== Sistema de Estacionamento ===");
        decimal precoInicial = LerDecimal("Informe o preço inicial: ");
        decimal precoHora = LerDecimal("Informe o preço por hora: ");

        var estacionamento = new Estacionamento(precoInicial, precoHora);

        while (true)
        {
            Console.WriteLine("\n--- Menu ---");
            Console.WriteLine("1 - Adicionar veículo");
            Console.WriteLine("2 - Remover veículo");
            Console.WriteLine("3 - Listar veículos");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha: ");
            var opc = Console.ReadLine();

            switch (opc)
            {
                case "1":
                    Console.Write("Placa do veículo (ex: ABC1D23): ");
                    var placaAdd = Console.ReadLine()?.Trim() ?? "";
                    if (estacionamento.AdicionarVeiculo(placaAdd))
                        Console.WriteLine("Veículo adicionado com sucesso.");
                    else
                        Console.WriteLine("Não foi possível adicionar. Verifique a placa (vazia ou já existente).");
                    break;

                case "2":
                    Console.Write("Placa do veículo a remover: ");
                    var placaRem = Console.ReadLine()?.Trim() ?? "";
                    var (ok, total, permanencia) = estacionamento.RemoverVeiculo(placaRem);
                    if (!ok)
                    {
                        Console.WriteLine("Veículo não encontrado no pátio.");
                    }
                    else
                    {
                        Console.WriteLine($"Permanência: {FormatarPermanencia(permanencia)}");
                        Console.WriteLine($"Total a pagar: {total.ToString("C", culture)}");
                        Console.WriteLine("Veículo removido com sucesso.");
                    }
                    break;

                case "3":
                    var lista = estacionamento.Listar();
                    if (lista.Count == 0)
                    {
                        Console.WriteLine("Nenhum veículo estacionado.");
                    }
                    else
                    {
                        Console.WriteLine("Veículos no pátio:");
                        foreach (var (placa, entrada) in lista)
                            Console.WriteLine($"- {placa} | Entrada: {entrada:dd/MM/yyyy HH:mm}");
                    }
                    break;

                case "0":
                    Console.WriteLine("Encerrando...");
                    return;

                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
        }

        // Local functions
        static decimal LerDecimal(string prompt)
        {
            var culture = CultureInfo.GetCultureInfo("pt-BR");
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                if (decimal.TryParse(s, NumberStyles.Number, culture, out var v) && v >= 0)
                    return v;

                Console.WriteLine("Valor inválido. Use formato numérico (ex: 10 ou 10,50).");
            }
        }

        static string FormatarPermanencia(TimeSpan ts)
        {
            // Ex.: "1h 23m" ou "42m"
            if (ts.TotalMinutes < 1) return $"{ts.Seconds}s";
            if (ts.TotalHours < 1) return $"{(int)ts.TotalMinutes}m";
            return $"{(int)ts.TotalHours}h {ts.Minutes}m";
        }
    }
}
