using UnityEngine;

public class Trap : MonoBehaviour {
    [SerializeField]
    private TrapType trapType;

    private TrapInternal trapFunction;
    private void Awake() {
        trapFunction = new TrapInternal();
    }
    private void OnTriggerEnter(Collider collider) {
        var characterMover = collider.GetComponent<IPlayerMover>();
        trapFunction.HandleCharacterEntered(characterMover, trapType);
        
    }
}
public class TrapInternal {
    public void HandleCharacterEntered(IPlayerMover characterMover, TrapType trapType) {
        if (characterMover.IsPlayer) {
            if (trapType == TrapType.Player) {
                characterMover.health--;
            }
        } else {
            if (trapType == TrapType.Npc) {
                characterMover.health--;
            }
        }
        
    }
}

public enum TrapType {
    Player,
    Npc
}