# Unity Particle Playground + Kinect

An experimental Unity demo that links the Microsoft Kinect sensor (Kinect for Windows SDK 1.8 / MS-SDK) with the Particle Playground 2 system. Detected users drive particle effects: when the Kinect manager recognises one or two players, the demo enables the corresponding particle emitters and character effects in the `FerTest1` scene.

> **This project is shared ONLY for educational purposes. Its use, direct or derived, for professional or economic purposes is not permitted.**

For security reasons, some parts of the project may have been edited or removed. Passwords, tokens, private paths and other sensitive values have been replaced or excluded where they were found.

## Authorship and third-party components

The original demo scripts and scene under `test1/Assets/_Fer` were created by **Fernans**. Third-party components retain their original authorship and licenses, including the Microsoft Kinect for Windows SDK samples, the MS-SDK Unity package, Particle Playground (Polyfied) and the Mixamo character assets. This repository does not claim ownership over those third-party components.

## Requirements / How to run

- **OS:** Windows 7 or Windows 8 (the Kinect for Windows SDK 1.8 era).
- **Hardware:** Kinect for Windows sensor.
- **Runtime/SDK:** Kinect for Windows SDK v1.8. The installer is larger than 100 MB and therefore is distributed as a Release asset (see below); it can also be downloaded from Microsoft's official Download Center.
- **Engine:** Unity 4.6.x. The main scene was last saved with Unity 4.6.0f3, and some imported assets come from Unity 4.0–4.5. Newer Unity versions may require an automatic project upgrade and are not guaranteed to work.
- **Third-party packages:** already imported under `test1/Assets`. The original packages are kept under `refs/kinect` and `refs/particles` for reference and re-import.
- **Steps:**
  1. Install the Kinect for Windows SDK v1.8 and connect the sensor.
  2. Open the `test1` folder as a Unity project.
  3. Open the scene `test1/Assets/_Fer/FerTest1.unity`.
  4. Press **Play**. If a package needs to be re-imported, use `refs/kinect/Kinect with MS-SDK.unitypackage` and `refs/particles/Particle Playground.unitypackage`.
- **Prebuilt demo:** `test1/Builds` contains an older Windows build of the demo.

> **Large files / multimedia assets**: files larger than 100 MB are not stored in this repository due to size. Download `Unity_ParticlePlayGround_Kinect-assets.zip` from the **Releases** tab and extract it into the project root, preserving the folder structure (the ZIP contains `refs/kinect/KinectSDK-v1.8-Setup.exe`). The same installer is available from Microsoft's official Download Center.

## Disclaimer

This software is provided **as is**, without any warranty of any kind, express or implied. No liability is accepted for errors, data loss or damages resulting from its use. You are responsible for complying with the licenses of the third-party SDKs and assets included or referenced by this project.

> **AI training**: the use of the content of this repository (code, assets, documentation) to train or fine-tune machine learning models or AI systems is expressly **not permitted**. All of the repository is licensed under CC-BY-NC-4.0 (see the `LICENSE` file).

---

# Unity Particle Playground + Kinect (Español)

Demo experimental de Unity que conecta el sensor Microsoft Kinect (Kinect for Windows SDK 1.8 / MS-SDK) con el sistema Particle Playground 2. Los usuarios detectados controlan efectos de partículas: cuando el gestor de Kinect reconoce a uno o dos jugadores, la demo activa los emisores de partículas y los efectos de personaje correspondientes en la escena `FerTest1`.

> **Este proyecto se comparte SOLO con valor educativo. No está permitido su uso (directo o derivado) para fines profesionales o económicos.**

Por motivos de seguridad, es posible que algunas partes del proyecto se encuentren editadas o eliminadas. Las contraseñas, tokens, rutas privadas y otros valores sensibles encontrados han sido reemplazados o excluidos.

## Autoría y componentes de terceros

Los scripts y la escena originales de la demo bajo `test1/Assets/_Fer` fueron creados por **Fernans**. Los componentes de terceros conservan su autoría y licencias originales, incluidos los ejemplos del SDK de Microsoft Kinect para Windows, el paquete Unity MS-SDK, Particle Playground (Polyfied) y los recursos de personajes de Mixamo. Este repositorio no reclama la propiedad de esos componentes de terceros.

## Requisitos / Cómo ejecutar

- **Sistema operativo:** Windows 7 u Windows 8 (época del Kinect for Windows SDK 1.8).
- **Hardware:** sensor Kinect for Windows.
- **Runtime/SDK:** Kinect for Windows SDK v1.8. El instalador supera los 100 MB y por eso se distribuye como recurso de la Release (ver más abajo); también puede descargarse desde el Centro de descargas oficial de Microsoft.
- **Motor:** Unity 4.6.x. La escena principal se guardó por última vez con Unity 4.6.0f3 y algunos recursos importados provienen de Unity 4.0–4.5. Las versiones más nuevas de Unity pueden requerir una actualización automática del proyecto y no están garantizadas.
- **Paquetes de terceros:** ya importados en `test1/Assets`. Los paquetes originales se conservan en `refs/kinect` y `refs/particles` como referencia y para reimportar.
- **Pasos:**
  1. Instalar Kinect for Windows SDK v1.8 y conectar el sensor.
  2. Abrir la carpeta `test1` como proyecto de Unity.
  3. Abrir la escena `test1/Assets/_Fer/FerTest1.unity`.
  4. Pulsar **Play**. Si hace falta reimportar algún paquete, usar `refs/kinect/Kinect with MS-SDK.unitypackage` y `refs/particles/Particle Playground.unitypackage`.
- **Demo precompilada:** `test1/Builds` contiene una build antigua de Windows de la demo.

> **Archivos grandes / recursos multimedia**: los archivos de más de 100 MB no se incluyen en este repositorio por su tamaño. Descarga `Unity_ParticlePlayGround_Kinect-assets.zip` desde la pestaña **Releases** y extráelo en la raíz del proyecto, manteniendo la estructura de carpetas (el ZIP contiene `refs/kinect/KinectSDK-v1.8-Setup.exe`). El mismo instalador está disponible en el Centro de descargas oficial de Microsoft.

## Aviso

Este software se proporciona **tal cual**, sin ningún tipo de garantía, expresa o implícita. No se acepta responsabilidad alguna por errores, pérdida de datos o daños derivados de su uso. Es responsabilidad del usuario cumplir con las licencias de los SDK y recursos de terceros incluidos o referenciados por este proyecto.

> **Entrenamiento de IA**: no se permite expresamente el uso del contenido de este repositorio (código, recursos, documentación) para entrenar o ajustar (*fine-tune*) modelos de aprendizaje automático o sistemas de IA. Todo el repositorio se publica con licencia CC-BY-NC-4.0 (ver el archivo `LICENSE`).
