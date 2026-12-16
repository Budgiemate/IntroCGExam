**Intro to CG Exam**

**Controls**
Space to shoot
WASD to move

**References and Citations**
Water normal map used from https://www.cadhatch.com/seamless-water-textures 
Ice Texture used from https://www.magnific.com/free-photos-vectors/seamless-ice-texture 
Sky cubemap used from cloudyskyboxes.com and was on my computer before the exam.

**Shader Explanations**

**Ice Reflection Shader**
This shader was done in 4 parts. one was the base color combining with the texture's color by multiplying them. 
<img width="459" height="224" alt="image" src="https://github.com/user-attachments/assets/991f77de-9148-4edc-acb5-2fd74d6abc09" />

The second was adding a rim light shader to make the ice in the middle look more rough.
<img width="470" height="261" alt="image" src="https://github.com/user-attachments/assets/eeca65cc-d9e8-48de-aeea-4d8012824e6f" />

The third was adding a normal map to add more texture and realism that many people have skated on this ice before.
<img width="263" height="242" alt="image" src="https://github.com/user-attachments/assets/1da53da7-e0eb-4757-b7e2-db7b89dbb4b5" />

The fourth was referencing a cubemap to make the ice reflect and actually look like ice. This is done by getting the view direction and using that vector to determine where in the cubemap should be referenced.
<img width="491" height="150" alt="image" src="https://github.com/user-attachments/assets/4e9c288a-548f-418f-8056-8eb7cff761bb" />

This shader was made to make the ice more realistic and more believable for players playing the game. Also was done to contrast the other more unrealistic shaders on the player and enemy team.

<img width="555" height="258" alt="image" src="https://github.com/user-attachments/assets/69f309fb-63fa-4362-a09a-1fc2cb57c004" />
<img width="668" height="287" alt="image" src="https://github.com/user-attachments/assets/800e43bc-16ca-4de8-9c67-4afc7ed6f911" />

**Transparency / Plexiglass Shader**
This shader is a simple one, and there are 3 parts.
The first is the base color of the glass which I made very slightly bluish white since plexiglass is almost entirely white but I thought it would be boring to only have it be white.
The second is the transparency which blending mode was set to alpha and is simply controlled by a decimal number I made the value 0.5 since plexiglass is very rough and would therefore lower the smoothness.
The third adds to the roughness by adding a normal map to increase the roughness of it and make it look beat up from players running into it. This was done by using a water normal map and stretching it horizontally to make it more plexi like.

As stated this shader improves the roughness of how the arena is being treated and gives some more realism to the scene. It also contrasts the future shaders.
<img width="576" height="248" alt="image" src="https://github.com/user-attachments/assets/fdd729d9-3c84-4e3f-a6d1-7aad5c6da9ef" />
<img width="656" height="161" alt="image" src="https://github.com/user-attachments/assets/63d17de4-61d8-4bf8-9033-34431ae5bafe" />

**Rim Lighting / First Half Shader**
This shader comprises of mainly just a fresnel effect with some added parameters like fresnel boost, and fresnel power to customize how I wanted the rim light to be.
This was done by getting the dot product from the normal and viewdirection vectors and minusing 1 from them to invert the dot product and make the affected objects stand out from the realistic plexi walls and ice.
This shader was made for putting on focus objects of the scene like the pucks you and the enemy shoot, the 2 nets, as well as the enemy and player.

<img width="329" height="253" alt="image" src="https://github.com/user-attachments/assets/07364d62-9bdd-4082-a41c-c821a639533d" />

<img width="335" height="179" alt="image" src="https://github.com/user-attachments/assets/59b061b2-e567-41da-8013-4e57c1502e3e" />

<img width="471" height="224" alt="image" src="https://github.com/user-attachments/assets/c7884116-925a-4c03-a339-0560e5a3e556" />


**Toonish Shader / Second Half shader**
This shader is done by getting the diffuse dot product but modify the value by multiplying by the number of light bands needed and then rounding to a whole number.
A texture was also applied to give the stadium a rougher look even if the light was cartoonish

<img width="566" height="459" alt="image" src="https://github.com/user-attachments/assets/c9ce8c16-4a42-4487-b371-f64de8ec0323" />

<img width="534" height="205" alt="image" src="https://github.com/user-attachments/assets/e6cb220f-9676-43a9-b085-44341a2f42ae" />

<img width="662" height="220" alt="image" src="https://github.com/user-attachments/assets/e1628c16-0468-4ada-b803-4eeb1ef7b1a4" />

<img width="644" height="278" alt="image" src="https://github.com/user-attachments/assets/a8e2d378-aea4-4ff7-905a-65839edc7787" />



