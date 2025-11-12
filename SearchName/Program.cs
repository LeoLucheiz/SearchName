string nome;
List<string> nomes = new List<string>  // lista já com nomes incluidos
{
    "nome1",
    "nome2",
    "nome3",
    "nome4",
    "nome5",
    "nome6",
};

// mostrando como pode-se adicionar um nome na lista

nomes.Add("nome7");

// mostrando como pode-se adicionar um nome na lista, digitado pelo úsuario

Console.WriteLine($"Digite eu nome para ser incluido: ");
nomes.Add(Console.ReadLine());  

// Procurando o nome do usuário e em que posição ele está locado.

Console.WriteLine("Digite o nome da pessoa que deseja encontrar, caso deseje sair, aperte 0");
nome = Console.ReadLine();
int indice = 0;
bool encontrado = false;



    while (indice < nomes.Count)
    {
        if (nomes[indice] == nome)
        {
            encontrado = true;
            break;
        }
        indice++;
    }

    if (encontrado)
    {
        Console.WriteLine($"Pessoa encontrada na posição {indice}");
       
    }
    else
    {
        Console.WriteLine("Pessoa não encontrada");
    }
Console.WriteLine("Sistema encerrado com sucesso");