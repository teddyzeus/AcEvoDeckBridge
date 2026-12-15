using System.Runtime.InteropServices;

// Transcription de SharedFileOut.h (Kunos, documentation du 2026-04-28) : mêmes noms, même ordre, mêmes types.
// Alignement C naturel, donc sans Pack ; les sous-structures SMEvo* ont la taille fixe donnée par la documentation.
// Conventions : bool -> byte (1 octet), char[n] -> byte[n], énumérations -> int, tableaux 2D -> tableaux plats.
// « car_ffb_mupliplier » est orthographié ainsi par Kunos.

#pragma warning disable CS0649 // champs jamais affectés : ils sont remplis par copie de la mémoire partagée

namespace AcEvoBridge.Telemetry;

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct SPageFilePhysics
{
    public int packetId;
    public float gas;
    public float brake;
    public float fuel;
    public int gear;
    public int rpms;
    public float steerAngle;
    public float speedKmh;
    public fixed float velocity[3];
    public fixed float accG[3];
    public fixed float wheelSlip[4];
    public fixed float wheelLoad[4];
    public fixed float wheelsPressure[4];
    public fixed float wheelAngularSpeed[4];
    public fixed float tyreWear[4];
    public fixed float tyreDirtyLevel[4];
    public fixed float tyreCoreTemperature[4];
    public fixed float camberRAD[4];
    public fixed float suspensionTravel[4];
    public float drs;
    public float tc;
    public float heading;
    public float pitch;
    public float roll;
    public float cgHeight;
    public fixed float carDamage[5];
    public int numberOfTyresOut;
    public int pitLimiterOn;
    public float abs;
    public float kersCharge;
    public float kersInput;
    public int autoShifterOn;
    public fixed float rideHeight[2];
    public float turboBoost;
    public float ballast;
    public float airDensity;
    public float airTemp;
    public float roadTemp;
    public fixed float localAngularVel[3];
    public float finalFF;
    public float performanceMeter;
    public int engineBrake;
    public int ersRecoveryLevel;
    public int ersPowerLevel;
    public int ersHeatCharging;
    public int ersIsCharging;
    public float kersCurrentKJ;
    public int drsAvailable;
    public int drsEnabled;
    public fixed float brakeTemp[4];
    public float clutch;
    public fixed float tyreTempI[4];
    public fixed float tyreTempM[4];
    public fixed float tyreTempO[4];
    public int isAIControlled;
    public fixed float tyreContactPoint[12]; // float[4][3]
    public fixed float tyreContactNormal[12]; // float[4][3]
    public fixed float tyreContactHeading[12]; // float[4][3]
    public float brakeBias;
    public fixed float localVelocity[3];
    public int P2PActivations;
    public int P2PStatus;
    public int currentMaxRpm;
    public fixed float mz[4];
    public fixed float fx[4];
    public fixed float fy[4];
    public fixed float slipRatio[4];
    public fixed float slipAngle[4];
    public int tcinAction;
    public int absInAction;
    public fixed float suspensionDamage[4];
    public fixed float tyreTemp[4];
    public float waterTemp;
    public fixed float brakeTorque[4];
    public int frontBrakeCompound;
    public int rearBrakeCompound;
    public fixed float padLife[4];
    public fixed float discLife[4];
    public int ignitionOn;
    public int starterEngineOn;
    public int isEngineRunning;
    public float kerbVibration;
    public float slipVibrations;
    public float roadVibrations;
    public float absVibrations;
}

[StructLayout(LayoutKind.Sequential, Size = 256)]
internal unsafe struct SMEvoTyreState
{
    public float slip;
    public byte @lock; // bool
    public float tyre_pressure;
    public float tyre_temperature_c;
    public float brake_temperature_c;
    public float brake_pressure;
    public float tyre_temperature_left;
    public float tyre_temperature_center;
    public float tyre_temperature_right;
    public fixed byte tyre_compound_front[33]; // char[33]
    public fixed byte tyre_compound_rear[33]; // char[33]
    public float tyre_normalized_pressure;
    public float tyre_normalized_temperature_left;
    public float tyre_normalized_temperature_center;
    public float tyre_normalized_temperature_right;
    public float brake_normalized_temperature;
    public float tyre_normalized_temperature_core;
}

[StructLayout(LayoutKind.Sequential, Size = 128)]
internal unsafe struct SMEvoDamageState
{
    public float damage_front;
    public float damage_rear;
    public float damage_left;
    public float damage_right;
    public float damage_center;
    public float damage_suspension_lf;
    public float damage_suspension_rf;
    public float damage_suspension_lr;
    public float damage_suspension_rr;
}

[StructLayout(LayoutKind.Sequential, Size = 64)]
internal unsafe struct SMEvoPitInfo
{
    public sbyte damage;
    public sbyte fuel;
    public sbyte tyres_lf;
    public sbyte tyres_rf;
    public sbyte tyres_lr;
    public sbyte tyres_rr;
}

[StructLayout(LayoutKind.Sequential, Size = 128)]
internal unsafe struct SMEvoElectronics
{
    public sbyte tc_level;
    public sbyte tc_cut_level;
    public sbyte abs_level;
    public sbyte esc_level;
    public sbyte ebb_level;
    public float brake_bias;
    public sbyte engine_map_level;
    public float turbo_level;
    public sbyte ers_deployment_map;
    public float ers_recharge_map;
    public byte is_ers_heat_charging_on; // bool
    public byte is_ers_overtake_mode_on; // bool
    public byte is_drs_open; // bool
    public sbyte diff_power_level;
    public sbyte diff_coast_level;
    public sbyte front_bump_damper_level;
    public sbyte front_rebound_damper_level;
    public sbyte rear_bump_damper_level;
    public sbyte rear_rebound_damper_level;
    public byte is_ignition_on; // bool
    public byte is_pitlimiter_on; // bool
    public sbyte active_performance_mode;
}

[StructLayout(LayoutKind.Sequential, Size = 128)]
internal unsafe struct SMEvoInstrumentation
{
    public sbyte main_light_stage;
    public sbyte special_light_stage;
    public sbyte cockpit_light_stage;
    public sbyte wiper_level;
    public byte rain_lights; // bool
    public byte direction_light_left; // bool
    public byte direction_light_right; // bool
    public byte flashing_lights; // bool
    public byte warning_lights; // bool
    public sbyte selected_display_index;
    public fixed sbyte display_current_page_index[16];
    public byte are_headlights_visible; // bool
}

[StructLayout(LayoutKind.Sequential, Size = 256)]
internal unsafe struct SMEvoSessionState
{
    public fixed byte phase_name[33]; // char[33]
    public fixed byte time_left[15]; // char[15]
    public int time_left_ms;
    public fixed byte wait_time[15]; // char[15]
    public int total_lap;
    public int current_lap;
    public int lights_on;
    public int lights_mode;
    public float lap_length_km;
    public int end_session_flag;
    public fixed byte time_to_next_session[15]; // char[15]
    public byte disconnected_from_server; // bool
    public byte restart_season_enabled; // bool
    public byte ui_enable_drive; // bool
    public byte ui_enable_setup; // bool
    public byte is_ready_to_next_blinking; // bool
    public byte show_waiting_for_players; // bool
}

[StructLayout(LayoutKind.Sequential, Size = 256)]
internal unsafe struct SMEvoTimingState
{
    public fixed byte current_laptime[15]; // char[15]
    public fixed byte delta_current[15]; // char[15]
    public int delta_current_p;
    public fixed byte last_laptime[15]; // char[15]
    public fixed byte delta_last[15]; // char[15]
    public int delta_last_p;
    public fixed byte best_laptime[15]; // char[15]
    public fixed byte ideal_laptime[15]; // char[15]
    public fixed byte total_time[15]; // char[15]
    public byte is_invalid; // bool
}

[StructLayout(LayoutKind.Sequential, Size = 64)]
internal unsafe struct SMEvoAssistsState
{
    public byte auto_gear;
    public byte auto_blip;
    public byte auto_clutch;
    public byte auto_clutch_on_start;
    public byte manual_ignition_e_start;
    public byte auto_pit_limiter;
    public byte standing_start_assist;
    public float auto_steer;
    public float arcade_stability_control;
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct SPageFileGraphicEvo
{
    public int packetId;
    public int status; // ACEVO_STATUS
    public ulong focused_car_id_a;
    public ulong focused_car_id_b;
    public ulong player_car_id_a;
    public ulong player_car_id_b;
    public ushort rpm;
    public byte is_rpm_limiter_on; // bool
    public byte is_change_up_rpm; // bool
    public byte is_change_down_rpm; // bool
    public byte tc_active; // bool
    public byte abs_active; // bool
    public byte esc_active; // bool
    public byte launch_active; // bool
    public byte is_ignition_on; // bool
    public byte is_engine_running; // bool
    public byte kers_is_charging; // bool
    public byte is_wrong_way; // bool
    public byte is_drs_available; // bool
    public byte battery_is_charging; // bool
    public byte is_max_kj_per_lap_reached; // bool
    public byte is_max_charge_kj_per_lap_reached; // bool
    public short display_speed_kmh;
    public short display_speed_mph;
    public short display_speed_ms;
    public float pitspeeding_delta;
    public short gear_int;
    public float rpm_percent;
    public float gas_percent;
    public float brake_percent;
    public float handbrake_percent;
    public float clutch_percent;
    public float steering_percent;
    public float ffb_strength;
    public float car_ffb_mupliplier;
    public float water_temperature_percent;
    public float water_pressure_bar;
    public float fuel_pressure_bar;
    public sbyte water_temperature_c;
    public sbyte air_temperature_c;
    public float oil_temperature_c;
    public float oil_pressure_bar;
    public float exhaust_temperature_c;
    public float g_forces_x;
    public float g_forces_y;
    public float g_forces_z;
    public float turbo_boost;
    public float turbo_boost_level;
    public float turbo_boost_perc;
    public int steer_degrees;
    public float current_km;
    public uint total_km;
    public uint total_driving_time_s;
    public int time_of_day_hours;
    public int time_of_day_minutes;
    public int time_of_day_seconds;
    public int delta_time_ms;
    public int current_lap_time_ms;
    public int predicted_lap_time_ms;
    public float fuel_liter_current_quantity;
    public float fuel_liter_current_quantity_percent;
    public float fuel_liter_per_km;
    public float km_per_fuel_liter;
    public float current_torque;
    public int current_bhp;
    public SMEvoTyreState tyre_lf;
    public SMEvoTyreState tyre_rf;
    public SMEvoTyreState tyre_lr;
    public SMEvoTyreState tyre_rr;
    public float npos;
    public float kers_charge_perc;
    public float kers_current_perc;
    public float control_lock_time;
    public SMEvoDamageState car_damage;
    public int car_location; // ACEVO_CAR_LOCATION
    public SMEvoPitInfo pit_info;
    public float fuel_liter_used;
    public float fuel_liter_per_lap;
    public float laps_possible_with_fuel;
    public float battery_temperature;
    public float battery_voltage;
    public float instantaneous_fuel_liter_per_km;
    public float instantaneous_km_per_fuel_liter;
    public float gear_rpm_window;
    public SMEvoInstrumentation instrumentation;
    public SMEvoInstrumentation instrumentation_min_limit;
    public SMEvoInstrumentation instrumentation_max_limit;
    public SMEvoElectronics electronics;
    public SMEvoElectronics electronics_min_limit;
    public SMEvoElectronics electronics_max_limit;
    public SMEvoElectronics electronics_is_modifiable;
    public int total_lap_count;
    public uint current_pos;
    public uint total_drivers;
    public int last_laptime_ms;
    public int best_laptime_ms;
    public int flag; // ACEVO_FLAG_TYPE
    public int global_flag; // ACEVO_FLAG_TYPE
    public uint max_gears;
    public int engine_type; // ACEVO_ENGINE_TYPE
    public byte has_kers; // bool
    public byte is_last_lap; // bool
    public fixed byte performance_mode_name[33]; // char[33]
    public float diff_coast_raw_value;
    public float diff_power_raw_value;
    public int race_cut_gained_time_ms;
    public int distance_to_deadline;
    public float race_cut_current_delta;
    public SMEvoSessionState session_state;
    public SMEvoTimingState timing_state;
    public int player_ping;
    public int player_latency;
    public int player_cpu_usage;
    public int player_cpu_usage_avg;
    public int player_qos;
    public int player_qos_avg;
    public int player_fps;
    public int player_fps_avg;
    public fixed byte driver_name[33]; // char[33]
    public fixed byte driver_surname[33]; // char[33]
    public fixed byte car_model[33]; // char[33]
    public byte is_in_pit_box; // bool
    public byte is_in_pit_lane; // bool
    public byte is_valid_lap; // bool
    public fixed float car_coordinates[180]; // float[60][3]
    public float gap_ahead;
    public float gap_behind;
    public byte active_cars;
    public float fuel_per_lap;
    public float fuel_estimated_laps;
    public SMEvoAssistsState assists_state;
    public float max_fuel;
    public float max_turbo_boost;
    public byte use_single_compound; // bool
    public fixed ulong car_ids[120]; // uint64_t[60][2]
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct SPageFileStaticEvo
{
    public fixed byte sm_version[15]; // char[15]
    public fixed byte ac_evo_version[15]; // char[15]
    public int session; // ACEVO_SESSION_TYPE
    public fixed byte session_name[33]; // char[33]
    public byte event_id;
    public byte session_id;
    public int starting_grip; // ACEVO_STARTING_GRIP
    public float starting_ambient_temperature_c;
    public float starting_ground_temperature_c;
    public byte is_static_weather; // bool
    public byte is_timed_race; // bool
    public byte is_online; // bool
    public int number_of_sessions;
    public fixed byte nation[33]; // char[33]
    public float longitude;
    public float latitude;
    public fixed byte track[33]; // char[33]
    public fixed byte track_configuration[33]; // char[33]
    public float track_length_m;
}
