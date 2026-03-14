# Unity Shader Demo

## 简介

演示Shader属性的动态修改。

## 教程

### 常用属性

```csharp
mat.SetColor("_Color", Color.white);
mat.SetFloat("_Glossiness", 0.5f);
mat.SetFloat("_Metallic", 0.5f);
mat.SetColor("_EmissionColor", Color.green);
mat.SetTexture("_MainTex", texture);
```

### 动画效果

```csharp
float value = Mathf.PingPong(Time.time, 1);
mat.SetFloat("_Property", value);
```
