using System.Linq;

public abstract class Personagem
{
    public string Nome { get; set; }
    public int Vida { get; set; }
    public int Mana { get; set; }
    public int Forca { get; set; }
    public int Inteligencia { get; set; }
    public int Destreza { get; set; }
    public List<TipoArma> TiposPodeEquipar { get; set; }
    protected IArma armaAtual { get; set; }
    protected List<StatusEffect> StatusEffects { get; set; }

    public Personagem(string nome, int vida, int mana, int forca, int inteligencia, int destreza, List<TipoArma> tiposPodeEquipar)
    {
        Nome = nome;
        Vida = vida;
        Mana = mana;
        Forca = forca;
        Inteligencia = inteligencia;
        Destreza = destreza;
        TiposPodeEquipar = tiposPodeEquipar;
        StatusEffects = new List<StatusEffect>();
    }
    public void EquiparArma(IArma arma)
    {
        if (TiposPodeEquipar.Contains(arma.Tipo))
            armaAtual = arma;
        else
            throw new Exception("Personagem não pode equipar esta arma");
    }
    public void Atacar(List<Personagem> alvos)
    {
        if (EstaAtordoado())
        {
            Console.WriteLine($"{Nome} está atordoado e não pode atacar!");
            return;
        }
        
        armaAtual.Atacar(this, alvos);
    }
    public abstract void PassivaPorTurno();
    public abstract void RecebeDano(int dano);
    public void AdicionarStatusEffect(StatusEffect statusEffect)
    {
        StatusEffects.Add(statusEffect);
    }
    public void RemoverStatusEffect(StatusEffect statusEffect)
    {
        if(statusEffect.Duracao <= 0)
            StatusEffects.Remove(statusEffect);
    }
    public void ProcessarStatusEffects()
    {
        var efeitosParaRemover = new List<StatusEffect>();
        
        foreach (var statusEffect in StatusEffects)
        {
            statusEffect.Aplicar(this);
            statusEffect.Duracao--;
            
            if (statusEffect.Duracao <= 0)
                efeitosParaRemover.Add(statusEffect);
        }
        
        foreach (var efeito in efeitosParaRemover)
            StatusEffects.Remove(efeito);
    }
    
    public bool EstaAtordoado()
    {
        return StatusEffects.Any(e => e is Atordoado);
    }
    
    public bool TemEfeitosAtivos()
    {
        return StatusEffects.Count > 0;
    }
}
