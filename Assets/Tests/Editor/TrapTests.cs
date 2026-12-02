using UnityEngine;
using NUnit.Framework;
using NSubstitute;

public class TrapTests {
    [Test]
    public void player_entering_player_targeted_trap_reduces_health_by_one() {
        TrapInternal trap = new TrapInternal();
        IPlayerMover characterMover = Substitute.For<IPlayerMover>();
        characterMover.IsPlayer.Returns(true);
        trap.HandleCharacterEntered(characterMover, TrapType.Player);
        Assert.AreEqual(-1, characterMover.health);

    }
    [Test]
    public void npc_entering_npc_targeted_trap_reduces_health_by_one() {
        TrapInternal trap = new TrapInternal();
        IPlayerMover characterMover = Substitute.For<IPlayerMover>();

        trap.HandleCharacterEntered(characterMover, TrapType.Npc);
        Assert.AreEqual(-1, characterMover.health);

    }
    [Test]
    public void player_entering_npc_targeted_trap_reduces_health_by_one() {
        TrapInternal trap = new TrapInternal();
        IPlayerMover characterMover = Substitute.For<IPlayerMover>();
        characterMover.IsPlayer.Returns(true);
        trap.HandleCharacterEntered(characterMover, TrapType.Npc);
        Assert.AreEqual(0, characterMover.health);

    }
    [Test]
    public void npc_entering_player_targeted_trap_reduces_health_by_one() {
        TrapInternal trap = new TrapInternal();
        IPlayerMover characterMover = Substitute.For<IPlayerMover>();
        
        trap.HandleCharacterEntered(characterMover, TrapType.Player);
        Assert.AreEqual(0, characterMover.health);

    }
    [Test]
    public void player_entering_player_targeted_trap_reduces_health_by_five() {
        TrapInternal trap = new TrapInternal();
        IPlayerMover characterMover = Substitute.For<IPlayerMover>();
        characterMover.IsPlayer.Returns(true);
        trap.HandleCharacterEntered(characterMover, TrapType.PlayerStrong);
        Assert.AreEqual(-5, characterMover.health);

    }
    [Test]
    public void player_entering_player_targeted_trap_increases_health_by_one() {
        TrapInternal trap = new TrapInternal();
        IPlayerMover characterMover = Substitute.For<IPlayerMover>();
        characterMover.IsPlayer.Returns(true);
        trap.HandleCharacterEntered(characterMover, TrapType.PlayerHeal);
        Assert.AreEqual(1, characterMover.health);

    }
}
