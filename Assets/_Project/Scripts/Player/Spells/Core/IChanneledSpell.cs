// Contrato para feitiços com um modo de "canalização": ativado ao segurar
// o botão de ataque, diferente do modo de clique rápido (Cast()).
// Genérico o suficiente para qualquer feitiço futuro que precise do
// padrão tap-vs-hold, sem exigir mudanças no PlayerSpellCaster a cada
// novo caso.
public interface IChanneledSpell
{
    //Verifica se a canalização pode começar (mana, cooldown, etc.).
    bool CanBeginChannel();

    //Chamado uma vez, no momento em que a canalização começa.
    void BeginChannel();

    //Chamado a cada frame enquanto o botão continua pressionado.
    void ChannelTick(float deltaTime);

    //Chamado uma vez, quando o botão é solto ou a canalização é interrompida.
    void EndChannel();
}