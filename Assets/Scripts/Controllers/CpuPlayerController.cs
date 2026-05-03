using UnityEngine;

public class CpuPlayerController : PlayerController
{
    protected override void AddPuckToObjectController(Puck puck)
    {
        _puckObjectController.AddPuckFromCPU(puck);
    }
}
