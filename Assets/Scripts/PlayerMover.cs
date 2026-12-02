using UnityEngine;

public class PlayerMover : MonoBehaviour, IPlayerMover {
    private CharacterController characterController;

    [SerializeField]
    private bool isPlayer;
    public bool IsPlayer => isPlayer;
    public int health {get; set;}
    void Awake() {
        characterController = GetComponent<CharacterController>();
    }

    void Update() {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        characterController.Move(new Vector3(horizontal, 0, vertical));
    }
}
public interface IPlayerMover {
    bool IsPlayer {get;}
    int health {get; set;}
}