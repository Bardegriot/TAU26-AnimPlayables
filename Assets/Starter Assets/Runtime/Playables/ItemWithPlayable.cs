using System;
using UnityEngine;
using TMPro;

public class ItemWithPlayable : MonoBehaviour
{
    #region Publics

    public AnimationClip m_animationClip;
    public Transform m_targetPoint;
    public TMP_Text m_interactionText;
    private Transform m_playerTransform;
    public float m_textApparitionRadius;
    public float m_textDisparitionRadius;
    public float m_textFadeSpeed;

    #endregion

    private void Start()
    {
        m_playerTransform = GameObject.FindWithTag("Player").transform;
    }

    private void Update()
    {
        if ((m_playerTransform.position - transform.position).magnitude >= m_textDisparitionRadius)
        {
            m_interactionText.alpha = Mathf.Lerp(m_interactionText.color.a, 0 , Time.deltaTime * m_textFadeSpeed);
        }
        else if ((m_playerTransform.position - transform.position).magnitude <= m_textApparitionRadius)
        {
            m_interactionText.alpha= Mathf.Lerp(m_interactionText.color.a, 1 , Time.deltaTime * m_textFadeSpeed);
        }
    }
}
