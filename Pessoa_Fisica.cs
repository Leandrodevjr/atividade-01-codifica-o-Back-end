namespace Desafio1
{
    // A classe Pessoa_Fisica herda todas as propriedades e métodos de Clientes (nome, endereco, valor, etc.).
    class Pessoa_Fisica : Clientes
    {
        // Propriedade exclusiva para armazenar o Cadastro de Pessoa Física.
        public string cpf { get; set; }
        
        // Propriedade exclusiva para armazenar o Registro Geral (Identidade).
        public string rg { get; set; }
    }
}