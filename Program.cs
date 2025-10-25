using System;
namespace Desafio1
{
    // A classe principal que contém a lógica de execução da aplicação.
    class Program
    {
        static void Main(string[] args)
        {
            float val_pag;
            
            // Coleta de dados básicos do cliente.
            Console.WriteLine("Informar Nome");
            string var_nome = Console.ReadLine();
            Console.WriteLine("Informar Endereço");
            string var_endereco = Console.ReadLine();
            
            // Pergunta para demonstrar a escolha da classe (Polimorfismo).
            Console.WriteLine("Pessoa Física (f) ou Jurídica (j) ?");
            string var_tipo = Console.ReadLine();
            
            // Estrutura condicional para instanciar a classe correta com base na entrada.
            if(var_tipo == "f")
            {
                // --- Pessoa Física --- 
                // Cria uma instância da classe filha Pessoa_Fisica.
                Pessoa_Fisica pf = new Pessoa_Fisica();
                
                // Atribui propriedades herdadas da classe Clientes.
                pf.nome = var_nome;
                pf.endereco = var_endereco;
                
                // Atribui propriedades específicas de Pessoa_Fisica.
                Console.WriteLine("Informar CPF:");
                pf.cpf = Console.ReadLine();
                Console.WriteLine("Informar RG:");
                pf.rg = Console.ReadLine();
                
                // Solicita o valor base para o cálculo do imposto.
                Console.WriteLine("Informe Valor de Compra:");
                val_pag = float.Parse(Console.ReadLine());
                
                // Chama o método Pagar_Imposto (Herdado de Clientes com 10% de imposto).
                pf.Pagar_Imposto(val_pag);
                
                // Exibe os resultados da Pessoa Física, incluindo o cálculo do imposto.
                Console.WriteLine("-------- Pessoa Física --------");
                Console.WriteLine("Nome ..........: " + pf.nome);
                Console.WriteLine("Endereço ......: " + pf.endereco);
                Console.WriteLine("CPF ...........: " + pf.cpf);
                Console.WriteLine("RG ............: " + pf.rg);
                // Utiliza a formatação "C" para exibir como moeda.
                Console.WriteLine("Valor de Compra: " + pf.valor.ToString("C"));
                Console.WriteLine("Imposto .......: " + pf.valor_imposto.ToString("C"));
                Console.WriteLine("Total a Pagar  : " + pf.total.ToString("C"));
            }
            // Segunda condição para Pessoa Jurídica.
            if(var_tipo == "j")
            {
                // --- Pessoa Jurídica --- 
                // Cria uma instância da classe filha Pessoa_Juridica.
                Pessoa_Juridica pj = new Pessoa_Juridica();
                
                // Atribui propriedades herdadas da classe Clientes.
                pj.nome = var_nome;
                pj.endereco = var_endereco;
                
                // Atribui propriedades específicas de Pessoa_Juridica.
                Console.WriteLine("Informar CNPJ:");
                pj.cnpj = Console.ReadLine();
                Console.WriteLine("Informar IE:");
                pj.ie = Console.ReadLine();
                
                // Solicita o valor base para o cálculo.
                Console.WriteLine("Informar Valor de Compra:");
                val_pag = float.Parse(Console.ReadLine());
                
                // Chama o método Pagar_Imposto, que está SOBRESCRITO (Polimorfismo)
                // e utiliza o cálculo de 20% de imposto.
                pj.Pagar_Imposto(val_pag);
                
                // Exibe os resultados da Pessoa Jurídica.
                Console.WriteLine("-------- Pessoa Jurídica --------");
                Console.WriteLine("Nome ..........: " + pj.nome);
                Console.WriteLine("Endereço ......: " + pj.endereco);
                Console.WriteLine("CNPJ ..........: " + pj.cnpj);
                Console.WriteLine("IE ............: " + pj.ie);
                // Utiliza a formatação "C" para exibir como moeda.
                Console.WriteLine("Valor de Compra: " + pj.valor.ToString("C"));
                Console.WriteLine("Imposto .......: " + pj.valor_imposto.ToString("C"));
                Console.WriteLine("Total a Pagar  : " + pj.total.ToString("C"));
            }
        }
    }
}