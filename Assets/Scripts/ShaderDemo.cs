using UnityEngine;

/// <summary>
/// 演示Shader材质效果
/// </summary>
public class ShaderDemo : MonoBehaviour
{
    private Material mat;
    private float time = 0f;

    void Start()
    {
        Renderer rend = GetComponent<Renderer>();
        mat = rend.material;
    }

    void Update()
    {
        time += Time.deltaTime;

        // 动态修改Shader属性

        // 颜色
        mat.SetColor("_Color", Color.Lerp(Color.red, Color.blue, Mathf.PingPong(time, 1)));

        // 主纹理偏移（滚动效果）
        Vector2 offset = mat.mainTextureOffset;
        offset.x = time * 0.1f;
        mat.mainTextureOffset = offset;

        // 发光强度
        mat.SetFloat("_EmissionIntensity", Mathf.PingPong(time * 2, 1));

        // 自定义属性
        // mat.SetFloat("_MyProperty", value);
    }

    // 创建简单的颜色Shader属性
    void SetBasicProperties()
    {
        // 标准Shader属性
        mat.SetColor("_Color", Color.white);
        mat.SetFloat("_Glossiness", 0.5f);
        mat.SetFloat("_Metallic", 0.5f);
        mat.SetColor("_EmissionColor", Color.black);

        // 透明度
        mat.SetFloat("_Mode", 0); // 0=Opaque, 1=Cutout, 2=Fade, 3=Transparent
    }
}
