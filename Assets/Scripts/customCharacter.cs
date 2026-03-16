using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class customCharacter : MonoBehaviour
{
    public Material[] torsoMaterials;
    public GameObject torso;
    private int currentTorsoIndex = 0;

    public Material[] legsMaterials;
    public GameObject[] legs;
    private int currentLegsIndex = 0;

    public Material[] feetMaterials;
    public GameObject[] feet;
    private int currentFeetIndex = 0;

    public Material[] otherMaterials;
    public GameObject[] otherParts;
    private int currentOtherIndex = 0;

    void Start()
    {
        if (torso != null && torsoMaterials.Length > 0)
        {
            Renderer renderer = torso.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material = torsoMaterials[currentTorsoIndex];
            }
        }

        if (legs.Length > 0 && legsMaterials.Length > 0)
        {
            foreach (GameObject leg in legs)
            {
                Renderer renderer = leg.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.material = legsMaterials[currentLegsIndex];
                }
            }
        }

        if (feet.Length > 0 && feetMaterials.Length > 0)
        {
            foreach (GameObject foot in feet)
            {
                Renderer renderer = foot.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.material = feetMaterials[currentFeetIndex];
                }
            }
        }

        if (otherParts.Length > 0 && otherMaterials.Length > 0)
        {
            foreach (GameObject part in otherParts)
            {
                Renderer renderer = part.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.material = otherMaterials[currentOtherIndex];
                }
            }
        }
    }

    public void NextTorsoMaterial()
    {
        if (torso != null && torsoMaterials.Length > 0)
        {
            Renderer renderer = torso.GetComponent<Renderer>();
            if (renderer != null)
            {
                currentTorsoIndex = (currentTorsoIndex + 1) % torsoMaterials.Length;
                renderer.material = torsoMaterials[currentTorsoIndex];
            }
        }
    }

    public void PreviousTorsoMaterial()
    {
        if (torso != null && torsoMaterials.Length > 0)
        {
            Renderer renderer = torso.GetComponent<Renderer>();
            if (renderer != null)
            {
                currentTorsoIndex = (currentTorsoIndex - 1 + torsoMaterials.Length) % torsoMaterials.Length;
                renderer.material = torsoMaterials[currentTorsoIndex];
            }
        }
    }

    public void NextLegsMaterial()
    {
        if (legs.Length > 0 && legsMaterials.Length > 0)
        {
            currentLegsIndex = (currentLegsIndex + 1) % legsMaterials.Length;
            Material nextMat = legsMaterials[currentLegsIndex];

            foreach (GameObject leg in legs)
            {
                Renderer renderer = leg.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.material = nextMat;
                }
            }
        }
    }

    public void PreviousLegsMaterial()
    {
        if (legs.Length > 0 && legsMaterials.Length > 0)
        {
            currentLegsIndex = (currentLegsIndex - 1 + legsMaterials.Length) % legsMaterials.Length;
            Material prevMat = legsMaterials[currentLegsIndex];

            foreach (GameObject leg in legs)
            {
                Renderer renderer = leg.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.material = prevMat;
                }
            }
        }
    }

    public void NextFeetMaterial()
    {
        if (feet.Length > 0 && feetMaterials.Length > 0)
        {
            currentFeetIndex = (currentFeetIndex + 1) % feetMaterials.Length;
            Material nextMat = feetMaterials[currentFeetIndex];

            foreach (GameObject foot in feet)
            {
                Renderer renderer = foot.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.material = nextMat;
                }
            }
        }
    }

    public void PreviousFeetMaterial()
    {
        if (feet.Length > 0 && feetMaterials.Length > 0)
        {
            currentFeetIndex = (currentFeetIndex - 1 + feetMaterials.Length) % feetMaterials.Length;
            Material prevMat = feetMaterials[currentFeetIndex];

            foreach (GameObject foot in feet)
            {
                Renderer renderer = foot.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.material = prevMat;
                }
            }
        }
    }

    public void NextOtherMaterial()
    {
        if (otherParts.Length > 0 && otherMaterials.Length > 0)
        {
            currentOtherIndex = (currentOtherIndex + 1) % otherMaterials.Length;
            Material nextMat = otherMaterials[currentOtherIndex];

            foreach (GameObject part in otherParts)
            {
                Renderer renderer = part.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.material = nextMat;
                }
            }
        }
    }

    public void PreviousOtherMaterial()
    {
        if (otherParts.Length > 0 && otherMaterials.Length > 0)
        {
            currentOtherIndex = (currentOtherIndex - 1 + otherMaterials.Length) % otherMaterials.Length;
            Material prevMat = otherMaterials[currentOtherIndex];

            foreach (GameObject part in otherParts)
            {
                Renderer renderer = part.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.material = prevMat;
                }
            }
        }
    }
}
