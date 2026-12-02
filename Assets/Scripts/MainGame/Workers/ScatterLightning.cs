using NUnit.Framework;
using UnityEngine;

public class ScatterLightning : MonoBehaviour
{
    private ParticleSystem lightning;


    private void Awake()
    {
        lightning = GetComponent<ParticleSystem>();
    }

    public void ActivateLightning(System.Numerics.Vector2 pos)
    {
        var main = lightning.main;
        var shape = lightning.shape;
        LightningParams parameters = TranslatePos(pos);

        main.startLifetime = parameters.strenght;
        shape.rotation = parameters.angle;

        lightning.Play();
    }

    private LightningParams TranslatePos(System.Numerics.Vector2 pos)
    {
        return lookupTable[(int)pos.X, (int)pos.Y];
    }

    public class LightningParams
    {
        public Vector3 angle;
        public float strenght;

        public LightningParams(Vector3 angle, float strenght)
        {
            this.angle = angle;
            this.strenght = strenght;
        }
    }

    private LightningParams[,] lookupTable = {
        { new LightningParams(new Vector3(0, 75, 0), 0.08f), new LightningParams(new Vector3(0, 50, 0), 0.1f), new LightningParams(new Vector3(0, 36, 0), 0.13f), },
        { new LightningParams(new Vector3(0, 55, 0), 0.04f), new LightningParams(new Vector3(0, 33, 0), 0.07f), new LightningParams(new Vector3(0, 21, 0), 0.1f), },
        { new LightningParams(Vector3.zero, 0.03f), new LightningParams(Vector3.zero, 0.06f), new LightningParams(Vector3.zero, 0.1f), },
        { new LightningParams(new Vector3(0, -55, 0), 0.04f), new LightningParams(new Vector3(0, -33, 0), 0.07f), new LightningParams(new Vector3(0, -21, 0), 0.1f), },
        { new LightningParams(new Vector3(0, -75, 0), 0.08f), new LightningParams(new Vector3(0, -50, 0), 0.1f), new LightningParams(new Vector3(0, -36, 0), 0.13f), }
    };
}
