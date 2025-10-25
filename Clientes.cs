namespace Desafio1
{
    // Classe base que representa um cliente genérico e suas transações fiscais.
    class Clientes
    {
        // Propriedade para armazenar o nome completo do cliente.
        public string nome { get; set; }
        
        // Propriedade para o endereço de cobrança ou residência.
        public string endereco { get; set; }
        
        // Armazena o valor bruto da transação (base de cálculo). Protegido contra alterações externas.
        public float valor { get; protected set; }
        
        // Armazena a quantia calculada do tributo (o imposto). Protegido contra alterações externas.
        public float valor_imposto { get; protected set; }
        
        // Armazena o valor final a ser pago (total = base + tributo). Protegido contra alterações externas.
        public float total { get; protected set; }

        // Método virtual para processar o pagamento do imposto sobre um valor (v).
        // Este método pode ser sobrescrito em classes filhas para variar a regra de cálculo.
        public virtual void Pagar_Imposto(float v)
        {
            // Atribui o valor de entrada (v) como a base da transação.
            this.valor = v;
            
            // Calcula o imposto como 10% do valor base.
            this.valor_imposto = this.valor * 10 / 100;
            
            // Calcula o total da transação somando o valor base e o tributo.
            this.total = this.valor + this.valor_imposto;
        }
    }
}