using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
{
    InputAction action;
    InputAction fireAction;
    Vector3 moveVector;
    Vector2 minbounds;
    Vector2 maxbounds;
    Shooter playershooter;

    [SerializeField] float moveSpeed = 10f;
    [SerializeField] float Leftbondpadding;
    [SerializeField] float Rightbondpadding;
    [SerializeField] float Topbondpadding;
    [SerializeField] float Bottombondpadding;
    void Start()
    {
        playershooter = GetComponent<Shooter>();
        action = InputSystem.actions.FindAction("Move");
        fireAction = InputSystem.actions.FindAction("Fire");
        Initbounds();
    }

    void Update()
    {
       MovePlayer();
       FireShooter();

    }
    void Initbounds()
    {
        Camera maincamera = Camera.main;
        minbounds = maincamera.ViewportToWorldPoint(new Vector2(0, 0));
        maxbounds = maincamera.ViewportToWorldPoint(new Vector2(1, 1));
    }
    void MovePlayer()
    {

        moveVector = action.ReadValue<Vector2>();
        Vector3 newpos=transform.position + moveVector * moveSpeed*Time.deltaTime;
        newpos.x = Mathf.Clamp(newpos.x, minbounds.x + Leftbondpadding, maxbounds.x - Rightbondpadding);
        newpos.y = Mathf.Clamp(newpos.y, minbounds.y + Bottombondpadding, maxbounds.y - Topbondpadding);
        transform.position = newpos;
        

    }
    void FireShooter()
    {
        playershooter.isFiring = fireAction.IsPressed();
    }
}
