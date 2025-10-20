public class AdagaSombria : IArma
{
    public string Nome => "Adaga Sombria";
    public int Dano => 10;
    public int CustoMana => 10;
    public TipoArma Tipo => TipoArma.Adaga;

    public void Atacar(Personagem atacante, List<Personagem> alvos)
    {
        if(atacante.Destreza < 12)
            throw new Exception("Destreza insuficiente para usar esta arma");
            
        if(atacante.Mana < CustoMana)
            throw new Exception("Mana insuficiente para usar esta arma");

        if(alvos.Count > 1)
            throw new Exception("Adaga Sombria não pode atacar mais de um alvo");

        atacante.Mana -= CustoMana;
        foreach (var alvo in alvos)
        {
            int danoFinal = CalcularDanoCritico();
            
            if(!alvo.TemEfeitosAtivos())
            {
                danoFinal *= 3;
                Console.WriteLine($"{atacante.Nome} executa um Ataque Furtivo! Dano triplo!");
            }
            
            alvo.Vida -= danoFinal;
        }
    }
    
    public int CalcularDanoCritico()
    {
        if(new Random().Next(0, 100) < 25)
            return (int)(Dano * 1.5);
        return Dano;
    }
}
