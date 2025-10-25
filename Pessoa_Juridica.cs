namespace Desafio1
{
    // A classe Pessoa_Juridica herda de Clientes, aplicando o princípio de Herança.
    class Pessoa_Juridica : Clientes
    {
        // Propriedade exclusiva para armazenar o Cadastro Nacional da Pessoa Jurídica (CNPJ).
        public string cnpj { get; set; }
        
        // Propriedade exclusiva para armazenar a Inscrição Estadual (IE).
        public string ie { get; set; }

        // Sobrescreve o método Pagar_Imposto da classe base (Clientes) para mudar a regra fiscal,
        // aplicando o princípio de Polimorfismo.
        public override void Pagar_Imposto(float v)
        {
            // Define o valor base da transação.
            this.valor = v;
            
            // Calcula o imposto como 20% do valor base (regra específica para Pessoa Jurídica).
            this.valor_imposto = this.valor * 20 / 100;
            
            // Calcula o total da transação.
            this.total = this.valor + this.valor_imposto;
        }
    }
}