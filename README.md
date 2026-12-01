# VR-Project-Meta-Quest

# ROMPE TODO – Virtual Reality Project

## 1. Project Title and Description

**Project Title: ROMPE TODO – Interactive Virtual Reality Experience**

ROMPE TODO is an interactive Virtual Reality experience developed using Unity and C#. The project allows users to interact with objects inside a virtual room using VR controllers and a baseball bat.

The main objective is to destroy different objects by hitting them with the bat. Each object has a specific number of hits required before it breaks, activating visual and sound effects.

The experience includes interactive elements, physics-based collisions, object destruction mechanics, and a user interface that displays the remaining time and the number of destroyed objects.

The project also features an initial menu, a victory screen, a Game Over screen, and options to restart or navigate through the game.

**Main Features:**

- Interactive Virtual Reality environment.
- Baseball bat grabbing and manipulation using VR controllers.
- Object destruction through collision detection.
- Hit counting system for breakable objects.
- Particle effects and sound effects.
- Game timer and destroyed-object counter.
- Initial menu and game navigation.
- Victory and Game Over screens.
- Restart functionality.

## 2. Technologies Used

The project was developed using the following technologies and tools:

- **Unity:** Unity 6.6 (6000.6.3f1).
- **Programming Language:** C#.
- **XR Interaction Toolkit:** Version 3.4.1.
- **XR Device Simulator:** For simulating VR controller interactions during development.
- **Android:** Application build platform.
- **Rigidbody and Colliders:** Physics simulation and collision detection.
- **Particle System:** Visual effects.
- **AudioSource:** Sound effects.
- **World Space Canvas:** Virtual user interface.
- **GitHub:** Source code hosting and version control.
- **Meta Quest:** Target Virtual Reality platform.

## 3. How to Build and Install the APK

### Build Requirements

To open and compile the project, the following components are required:

- Unity Hub.
- Unity Editor compatible with the project.
- Android Build Support module.
- Android SDK and NDK.
- XR Interaction Toolkit 3.4.1.
- Required Unity project packages and dependencies.

### Build Instructions

1. Clone or download this GitHub repository.
2. Open Unity Hub.
3. Select the option to add an existing project.
4. Locate and select the downloaded project folder.
5. Open the project using the compatible Unity Editor version.
6. Wait for Unity to import the assets and packages.
7. Open **File → Build Profiles**.
8. Select Android as the active build platform.
9. Verify that the `DemoScene` is included in the Scene List.
10. Review the Android build configuration.
11. Click **Build** to generate the APK file.
12. Select a destination folder to save the generated application.

### Installation Instructions

1. Download the generated APK file.
2. Transfer the APK to a compatible Meta Quest device.
3. Install the application using a compatible Android installation method.
4. Launch the application from the device's application library.
5. Put on the headset and use the VR controllers to interact with the virtual environment.

### APK Download

The compiled Android application is available through Google Drive.

**Google Drive APK:** (https://unadvirtualedu-my.sharepoint.com/:u:/g/personal/dalopezrodr_unadvirtual_edu_co/IQDErJN55_r0Srz_-qLgJTBTAcjcrUAI_l3PIud4k_-WDlY?e=ySlibw)

## 4. Known Issues and Future Improvements

### Current Status

The project was compiled into an Android APK and tested on a Meta Quest device by the course tutor.

The development process included verification of the main gameplay mechanics, object interactions, collision detection, visual effects, sound effects, and user interface functionality.

### Future Improvements

Potential improvements for future versions include:

- Further optimization of rendering performance.
- Adding more interactive objects and destruction mechanics.
- Improving visual effects and animations.
- Expanding the virtual environment.
- Adding new gameplay challenges and levels.
- Improving interaction feedback and user experience.
- Continuing performance optimization for Virtual Reality devices.

## 5. AI Tools Used

Artificial Intelligence tools were used as support during selected stages of the project development process, mainly for technical guidance, programming assistance, troubleshooting, and documentation.

**AI Tool: ChatGPT (OpenAI).**

ChatGPT was used to support activities such as:

- Understanding and developing C# scripts in Unity.
- Troubleshooting collision detection using `OnCollisionEnter`.
- Reviewing object interaction mechanics.
- Understanding XR Interaction Toolkit components.
- Identifying and resolving programming errors.
- Exploring accessibility alternatives for Virtual Reality locomotion.
- Supporting technical documentation.

AI-generated suggestions were reviewed and adapted during development. The implementation, integration, configuration, and testing of the final project were carried out by the developer.
