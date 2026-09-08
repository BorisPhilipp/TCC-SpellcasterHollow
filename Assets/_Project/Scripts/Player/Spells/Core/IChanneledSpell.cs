public interface IChanneledSpell
{
    //Verifica se a canalização pode começar 
    bool CanBeginChannel();

    // canalização começa.
    void BeginChannel();

    // Chamado a cada frame enquanto o botão continua pressionado.
    void ChannelTick(float deltaTime);

    //Chamado uma vez, quando o botão é solto ou a canalização é interrompida.
    void EndChannel();
}