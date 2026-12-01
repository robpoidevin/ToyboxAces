using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
public enum ButtonColourTarget
    {
        IMAGE, TEXT
    }

[RequireComponent(typeof(Button))]
public class ButtonDefinition : MonoBehaviour
{
    public bool animated = false;
    public Color hoverTint = Color.gray;
    public Color unselectedTint = Color.lightGray;
    public Color selectedTint = Color.white;
    public List<GameObject> meAndChildrenIColour = new();
    public bool selected = false;
    private Button Button;
    private Image Image;
    private bool disableControls = false;
    private Animator animator;

    public AudioClip swapToSFX;
    public AudioClip confirmSFX;
    public float confirmTime;

    public string descText = "Unimplemented";
    public GameObject previousMenu = null;
    public GameObject hoverDisplay = null;
    public ButtonColourTarget hoverDisplayColourTarget = ButtonColourTarget.TEXT;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Button = GetComponent<Button>();
        Image = GetComponent<Image>();
        animated = TryGetComponent<Animator>(out animator);

        if (!animated)
        {
            if (selected)
            {
                for (int i = 0; i < meAndChildrenIColour.Count; i++)
                {
                    if (meAndChildrenIColour[i].GetComponent<Image>() != null) meAndChildrenIColour[i].GetComponent<Image>().color = selectedTint;
                    else if (meAndChildrenIColour[i].GetComponent<TextMeshProUGUI>() != null) meAndChildrenIColour[i].GetComponent<TextMeshProUGUI>().color = selectedTint;
                }
            }
            else
            {
                for (int i = 0; i < meAndChildrenIColour.Count; i++)
                {
                    if (meAndChildrenIColour[i].GetComponent<Image>() != null) meAndChildrenIColour[i].GetComponent<Image>().color = unselectedTint;
                    else if (meAndChildrenIColour[i].GetComponent<TextMeshProUGUI>() != null) meAndChildrenIColour[i].GetComponent<TextMeshProUGUI>().color = unselectedTint;
                }
            }
        }
        
    }
    public void SwappedTo()
    {
        selected = true;
        if (hoverDisplay != null)
        {
            hoverDisplay.SetActive(true);
            for (int i = 0; i < hoverDisplay.transform.childCount; i++)
            {
                Transform child = hoverDisplay.transform.GetChild(i);
                for (int j = 0; j < child.GetComponent<ButtonDefinition>().meAndChildrenIColour.Count; j++)
                {
                    if (child.GetComponent<ButtonDefinition>() != null)
                    {
                        if (child.GetComponent<ButtonDefinition>().meAndChildrenIColour[j].GetComponent<Image>() != null) child.GetComponent<ButtonDefinition>().meAndChildrenIColour[j].GetComponent<Image>().color = hoverTint;
                        if (child.GetComponent<ButtonDefinition>().meAndChildrenIColour[j].GetComponent<TextMeshProUGUI>() != null) child.GetComponent<ButtonDefinition>().meAndChildrenIColour[j].GetComponent<TextMeshProUGUI>().color = hoverTint;
                    }
                }
            }
        }
            if (swapToSFX != null)
        {
            AudioSource.PlayClipAtPoint(swapToSFX, Vector3.zero);
        }
        if (animated)
        {
            animator.SetBool("Selected", selected);
        }
        else
        {
            for (int i = 0; i < meAndChildrenIColour.Count; i++)
            {
                if (meAndChildrenIColour[i].GetComponent<Image>() != null) meAndChildrenIColour[i].GetComponent<Image>().color = selectedTint;
                else if (meAndChildrenIColour[i].GetComponent<TextMeshProUGUI>() != null) meAndChildrenIColour[i].GetComponent<TextMeshProUGUI>().color = selectedTint;
            }
        }
    }

    public void SwappedOff()
    {
        selected = false;
        if (hoverDisplay != null) hoverDisplay.SetActive(false);
        if (animated)
        {
            animator.SetBool("Selected", selected);
        }
        else
        {
            for (int i = 0; i < meAndChildrenIColour.Count; i++)
            {
                if (meAndChildrenIColour[i].GetComponent<Image>() != null) meAndChildrenIColour[i].GetComponent<Image>().color = unselectedTint;
                else if (meAndChildrenIColour[i].GetComponent<TextMeshProUGUI>() != null) meAndChildrenIColour[i].GetComponent<TextMeshProUGUI>().color = unselectedTint;
            }
        }
    }
    public void SetSelected()
    {
        selected = true;
    }
    public void SetUnselected()
    {
        selected = false;
    }
    public IEnumerator ClickButton()
    {
        if (!disableControls)
        {
            disableControls = true;

            if (confirmSFX != null)
            {
                AudioSource.PlayClipAtPoint(confirmSFX, Vector3.zero);
            }

            yield return new WaitForSeconds(confirmTime);

            Button.onClick.Invoke();
            disableControls = false;
        }
    }
    public bool GetDisableControls()
    {
        return disableControls;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
