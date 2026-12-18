extends Node3D

@onready var xr_origin: XROrigin3D = $XROrigin3D
@onready var camera: XRCamera3D = $XROrigin3D/XRCamera3D
@onready var left_hand: XRController3D = $XROrigin3D/LeftHand
@onready var right_hand: XRController3D = $XROrigin3D/RightHand

var xr_interface: XRInterface
var previous_left := Vector3.ZERO
var previous_right := Vector3.ZERO
var hand_velocity := Vector3.ZERO
var gravity := 9.8
var movement_enabled := false

func _ready() -> void:
    xr_interface = XRServer.find_interface("OpenXR")
    if xr_interface and xr_interface.is_initialized():
        movement_enabled = true
        get_viewport().use_xr = true
    else:
        push_warning("OpenXR is not active. Run this build on a supported Quest headset.")
    previous_left = left_hand.global_position
    previous_right = right_hand.global_position

func _physics_process(delta: float) -> void:
    if not movement_enabled:
        return
    var left_now := left_hand.global_position
    var right_now := right_hand.global_position
    var left_delta := left_now - previous_left
    var right_delta := right_now - previous_right
    var push := Vector3.ZERO
    if left_hand.has_tracking_data():
        push -= left_delta
    if right_hand.has_tracking_data():
        push -= right_delta
    push.y = 0.0
    if push.length() > 0.001:
        xr_origin.position += push * 1.7
    previous_left = left_now
    previous_right = right_now
