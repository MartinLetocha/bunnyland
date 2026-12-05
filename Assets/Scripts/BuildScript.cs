using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class BuildScript : MonoBehaviour
{
    private bool menuOpen = false; //if false, don't show building
    private int menuType = -1;
    private int activeBuildingType = 0;
    
    public GameObject[] buildings = new GameObject[10];
    /// <summary>
    /// Instantiate on start, disable, enable on menu active with shader, when placed, disable special shader,
    /// let it in place and instantiate another disabled version. Put location into list and
    /// disable putting more buildings nearby to existing ones.
    /// Two shaders, blue for unplaced and red for can't be placed
    /// </summary>
    private List<BuildingScript> buildingsInScene = new List<BuildingScript>();
    private GameObject building;
    private Renderer buildingRenderer;
    public Terrain terrain;
    public Transform player;
    public float yOffset = 1.25f;
    public InputActionReference scroll;
    public InputActionReference build;
    public float yOffsetChangeInScroll = 0.01f;
    public float radius = 3;
    
    public Material validMaterial;
    public Material invalidMaterial;
    void Start()
    {
        EventHandler.OnNotifyNumberPress += OnNotifyNumberPress;
        EventHandler.OnMenuOpened += MenuChange;
        building = Instantiate(buildings[0], new Vector3(0,3,5), Quaternion.Euler(new Vector3(0,180,0)), player);
        buildingRenderer = building.GetComponentInChildren<Renderer>();
        building.SetActive(false);
        ChangeValidity(true);
    }

    void OnDestroy()
    {
        EventHandler.OnNotifyNumberPress -= OnNotifyNumberPress;
        EventHandler.OnMenuOpened -= MenuChange;
    }

    private void MenuChange(bool open, int type)
    {
        bool overturn = menuOpen && menuType == 1 && open;
        menuOpen = open;
        menuType = type;
        building.SetActive((open && type == 1) || overturn);
    }

    private void OnNotifyNumberPress(int id)
    {
        activeBuildingType = id;
    }

    void ChangeValidity(bool valid)
    {
        Material[] materials = new Material[buildingRenderer.materials.Length];
        for (var index = 0; index < materials.Length; index++)
        {
            if (valid)
            {
                materials[index] = validMaterial;
            }
            else
            {
                materials[index] = invalidMaterial;
            }
        }
        buildingRenderer.materials = materials;
    }
    
    void Update()
    {
        if (menuOpen && menuType == 1)
        {
            bool canBePlaced = true;
            foreach (var buildingSc in buildingsInScene)
            {
                if (Vector3.Distance(buildingSc.transform.position, building.transform.position) <= radius)
                {
                    canBePlaced = false;
                    break;
                }
            }
            ChangeValidity(canBePlaced);
        
            var scrollY = scroll.action.ReadValue<Vector2>().y;
            yOffset += scrollY * yOffsetChangeInScroll;
            
            var ty = terrain.SampleHeight(building.transform.position) + yOffset;
            building.transform.position = new Vector3(building.transform.position.x, ty, building.transform.position.z);

            if (build.action.WasPressedThisFrame() && canBePlaced)
            {
                var b = Instantiate(buildings[activeBuildingType], new Vector3(building.transform.position.x, ty, building.transform.position.z), building.transform.rotation, this.transform);
                buildingsInScene.Add(b.GetComponent<BuildingScript>());
            }
        }
    }
}
