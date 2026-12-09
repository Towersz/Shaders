# Shaders — Estudos de Shaders na Unity (URP)

Coleção de estudos de shaders feitos na **Unity 6 (6000.3.10f1)** com o **Universal Render Pipeline (URP 17.3)**. Cada efeito tem a sua pasta em `Assets/Shader Graphs/`, com o shader, os materiais, as texturas e uma cena de demonstração.

| Efeito | Técnica | Cena |
|---|---|---|
| 🌊 Água Estilizada | Shader HLSL escrito à mão | `Agua Estilizada/Agua_Estilizada.unity` |
| 🔥 Dissolve | Shader Graph + script C# | `Dissollve/Dissolve.unity` |
| 🌱 Grama com Vento | Shader Graph + Sub Graph | `Grass/Grass_Shader.unity` |
| ✨ Glow e Holograma | Shader Graph (Fresnel) | `Glow e Holograma/2- glowing edges.unity` |
| ⚡ Faíscas | Partículas + Shader Graph HDR | `Particulas/Spark/Spark.unity` |

---

## 🌊 Água Estilizada


https://github.com/user-attachments/assets/8c6b2862-b0c3-489e-8fbc-d3790b2a9bb8


Shader escrito em HLSL para o URP (`AguaEstilizadaURP.shader`), aplicado na malha `Agua.fbx`.

- **Cor por profundidade:** mistura entre a cor de água rasa e a de água profunda, com opacidade ajustável.
- **UV animada:** duas camadas da textura de cáusticas (`T_Agua_Causticas.png`) andando em direções diferentes, com distorção de UV.
- **Espuma:** máscara própria (`T_Agua_MascaraEspuma.png`) com limite, suavidade e espuma extra nas cristas das ondas.
- **Ondas por vértice:** amplitude, frequência e velocidade controláveis.
- **Fresnel e brilho especular** para dar o reflexo nas bordas.

| Propriedade | Função |
|---|---|
| `_ShallowColor` / `_DeepColor` / `_FoamColor` | Cores da água rasa, profunda e da espuma |
| `_UVSpeed1` / `_UVSpeed2` / `_FoamUVSpeed` | Velocidade das camadas de textura |
| `_FoamCutoff` / `_FoamSoftness` / `_WaveCrestFoam` | Forma da espuma |
| `_WaveAmplitude` / `_WaveFrequency` / `_WaveSpeed` | Ondas |
| `_FresnelPower` / `_SpecularStrength` / `_SpecularPower` | Iluminação |

---

## 🔥 Dissolve



https://github.com/user-attachments/assets/4840730b-046a-4e29-a9a3-36ff2900bf17



Shader Graph (`Dissolve.shadergraph`) que faz o objeto "desmanchar" usando ruído.

- **Simple Noise** + **Step** com o valor `Cutoff` recortam o objeto pelo canal Alpha.
- Uma faixa de borda (`Edge Size`) recebe a cor emissiva `Color edge`, criando o contorno brilhante.
- Propriedades: `main color`, `Color edge`, `Cutoff`, `Edge Size`, `Noise Scale`.

**Controle em jogo:** o script `DissolveController.cs` anima o `_Cutoff` do material.

- Aperte **D** para dissolver / reconstruir o objeto.
- `dissolveSpeed` define a velocidade da transição.
- A sombra é desligada quando o objeto passa da metade da dissolução.

---

## 🌱 Grama com Vento


https://github.com/user-attachments/assets/14719f61-71c8-4bed-baa4-d0b75c0d3685



Shader Graph (`Grass Sway.shadergraph`) que balança a grama com o vento, deslocando os vértices.

- O Sub Graph `Grass_Noise.shadersubgraph` gera um **Gradient Noise** que se move com o **Time** (Tiling And Offset), simulando rajadas de vento.
- O deslocamento é aplicado com **Lerp** pela coordenada UV, então a base da grama fica parada e só a ponta se mexe.
- Propriedades: `Main Tex`, `Wind Speed`, `Wind Strength`.

---

## ✨ Glow e Holograma

<img width="971" height="629" alt="glow" src="https://github.com/user-attachments/assets/f4261867-7c71-4406-bb55-7e824123d94b" />


https://github.com/user-attachments/assets/34eeee5a-4755-4848-a1c9-005a951becba



Dois Shader Graphs baseados em **Fresnel Effect**, aplicados no robô *Blast Bot* (`Assets/Shader Graphs/Blast Bot`).

**Shiny Edge** (`Shiny Edge.shadergraph`) — imagem acima
- Mantém a textura e o normal map do modelo e soma um brilho nas bordas (Fresnel).
- Propriedades: `Main Color`, `Main tex`, `Normal tex`, `Rim Power`.

**Force Field / Holograma** (`Force field Lined.shadergraph`) — vídeo acima
- Fresnel nas bordas + linhas horizontais (`Forcefield Line.png`) que correm pelo objeto usando a posição no mundo e o **Time**.
- Propriedades: `Main Color`, `Main tex`, `Shield Lines Tex`, `Line Scale`, `Line Speed`, `Line Stregth`, `Rim Power`.

---
## 🧰 Tecnologias

- Unity 6 · Universal Render Pipeline 17.3
- Shader Graph · HLSL
- Input System 1.18
