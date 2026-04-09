using System;

class Program{
    static void Main(){
        [cite_start]
        Console.WriteLine("Nome: Seu Nome");
        Console.WriteLine("Idade: 20 anos");

        [cite_start]
        Console.Write("Digite um número: ");
        int num = int.Parse(Console.ReadLine());
        Console.WriteLine($"O dobro é: {num * 2}");

        [cite_start]
        Console.Write("Informe sua idade: ");
        int idade = int.Parse(Console.ReadLine());
        if (idade >= 18) Console.WriteLine("Maior de idade");
        else Console.WriteLine("Menor de idade");

        [cite_start]
        int somaTotal = 0;
        int entrada;
        do{
            Console.Write("Digite um número (0 para sair): ");
            entrada = int.Parse(Console.ReadLine());
            somaTotal += entrada;
        } while (entrada != 0);
        Console.WriteLine($"Soma total: {somaTotal}");
    }
}

[cite_start]
public class Carro{
    public string Marca{ get; set; }
    public string Modelo{ get; set; }
    public int Ano{ get; set; }

    [cite_start]
    public void ExibirDados(){
        Console.WriteLine($"Carro: {Marca} {Modelo}, Ano: {Ano}");
    }
}

[cite_start]
public class Calculos{
    [cite_start]public static int Soma(int a, int b) => a + b; [cite: 38, 39]
    [cite_start]public static bool EhPar(int n) => n % 2 == 0; [cite: 41, 42]
    [cite_start]public static int Maior(int a, int b) => a > b ? a : b; [cite: 44, 45]
}

[cite_start]
[cite_start]Carro[] frota = new Carro[3]; [cite: 102]

for(int i = 0; i < 3; i++){
    frota[i] = new Carro();
    Console.WriteLine($"\nDados do Carro {i + 1}:");
    Console.Write("Marca: ");
    [cite_start]frota[i].Marca = Console.ReadLine(); [cite: 105]
    Console.Write("Modelo: ");
    [cite_start]frota[i].Modelo = Console.ReadLine(); [cite: 105]
    Console.Write("Ano: ");
    [cite_start]frota[i].Ano = int.Parse(Console.ReadLine()); [cite: 105]
}

[cite_start]
double somaAnos = 0;
foreach (var c in frota){
    c.ExibirDados();
    somaAnos += c.Ano;
}
[cite_start]Console.WriteLine($"Média dos anos: {somaAnos / 3}"); [cite: 110]
