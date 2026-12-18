# Gorrila Run

An original, Gorilla Tag-inspired VR movement game for Meta Quest 3S.

## Planned starter features
- First-person VR camera and tracked left/right hands
- Arm-swing locomotion with hand push-off against the world
- Jumping and climbing-style movement
- A simple practice arena with platforms
- A foundation for adding multiplayer, cosmetics, and tag modes later

## Project
This is a Unity project targeting Android/Meta Quest. The starter scene is generated automatically by the editor build script.

- Unity: 2022.3 LTS
- XR: Unity OpenXR
- Build target: Android (ARM64)

## Build
The GitHub Actions workflow is in `.github/workflows/build-quest.yml`. It needs a valid Unity Personal or Pro license supplied as the repository secret `UNITY_LICENSE`. Without that secret, GitHub cannot run the Unity Editor build.

The first build is a development APK. It is not a finished multiplayer game yet; this repository is the playable foundation to build on.

## Controls
- Move by pushing your tracked hands against surfaces.
- Pull your hands down/back to push yourself forward/up.
- Use both hands to climb and launch yourself.

## Note
This is an original project and is not affiliated with or a copy of Gorilla Tag.
