using UnityEngine;

public class BunnySpawner : MonoBehaviour
{
    public Terrain terrain;
    public GameObject bunny;
    public PlayerMovement player;

    void Start()
    {
        SpawnInitial();
    }

    public void RemoveBunnyFromPlayer()
    {
        player.DiscardBunny();
    }

    public void GiveBunnyToPlayer(BunnyAI bnuy)
    {
        player.ReceiveBunny(bnuy);
    }

    public void SpawnNew(BunnyAI parent1, BunnyAI parent2, Vector3 position)
    {
        position.y = terrain.SampleHeight(position);
        var bunny = Instantiate(this.bunny, pos, Quaternion.identity, this.transform);
        var data = bunny.GetComponent<BunnyData>();
        data.name = names[random]; //pseudo
        data.furColor = Color.Random(); //pseudo
    }

    void SpawnInitial()
    {
        Vector3 pos = new Vector3(10, 0, 0);
        pos.y = terrain.SampleHeight(pos);
        var bunny = Instantiate(this.bunny, pos, Quaternion.identity, this.transform);
        var data = bunny.GetComponent<BunnyData>();
        data.Name = "Cassandra";
        data.furColor = Color.sandyBrown;
        data.bowEnabled = true;

        pos = new Vector3(10, 0, 5);
        pos.y = terrain.SampleHeight(pos);
        bunny = Instantiate(this.bunny, pos, Quaternion.identity, this.transform);
        data = bunny.GetComponent<BunnyData>();
        data.Name = "Bela";
        data.furColor = Color.softYellow;
        data.eyelinerEnabled = true;

        pos = new Vector3(10, 0, 8);
        pos.y = terrain.SampleHeight(pos);
        bunny = Instantiate(this.bunny, pos, Quaternion.identity, this.transform);
        data = bunny.GetComponent<BunnyData>();
        data.Name = "Foot";
        data.furColor = Color.gray;
        data.chokerEnabled = true;
        data.chokerColor = Color.red;

        pos = new Vector3(10, 0, 10);
        pos.y = terrain.SampleHeight(pos);
        bunny = Instantiate(this.bunny, pos, Quaternion.identity, this.transform);
        data = bunny.GetComponent<BunnyData>();
        data.Name = "Daniela";
        data.flowerEnabled = true;

        pos = new Vector3(10, 0, 12);
        pos.y = terrain.SampleHeight(pos);
        bunny = Instantiate(this.bunny, pos, Quaternion.identity, this.transform);
        data = bunny.GetComponent<BunnyData>();
        data.Name = "Sam";
        data.furColor = Color.saddleBrown;
        data.hornsEnabled = true;
    }


    void Update()
    {
    }
}