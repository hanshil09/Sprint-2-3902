using ArmadilloGame.Interfaces;

namespace ArmadilloGame.Entities;

internal sealed class RespawnProtection(IPlayer player, IPlayerHost host)
    : PlayerDecorator(player, host, 3000)
{
    public override bool IsInvincible => true;
    public override bool TakeDamage() => false;
}
