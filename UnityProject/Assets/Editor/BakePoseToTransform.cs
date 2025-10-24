using UnityEngine;
using UnityEditor;
using System;

public class BakePoseToTransform : MonoBehaviour
{
    [MenuItem("GameObject/Bake Pose To Transform")]
    static void BakePose()
    {
        GameObject selected = Selection.activeGameObject;

        if (selected == null)
        {
            Debug.LogWarning("Lütfen sahnede bir obje seç.");
            return;
        }

        Animator animator = selected.GetComponent<Animator>();
        if (animator == null)
        {
            Debug.LogWarning("Animator bileşeni bulunamadı.");
            return;
        }

        AnimationClip clip = animator.runtimeAnimatorController.animationClips[0];

        if (clip == null)
        {
            Debug.LogWarning("Animasyon klibi bulunamadı.");
            return;
        }

        clip.SampleAnimation(selected, 0);
        Debug.Log("Poz başarıyla uygulandı. Şimdi prefab olarak kaydedebilirsin!");
    }
}
