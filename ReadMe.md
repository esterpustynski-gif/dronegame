Validation

Part 3: Hooke's Law

The rope was allowed to hang vertically until it stopped oscillating. The distance between the top two vertices and the bottom two vertices was measured using Vector3.Distance(). The rope consists of 10 vertices, with 9 movable vertices weighing 1 kg each. The spring constant is 3000 N/m and the resting length is 0.3 m.
Using Hooke's Law: F = kx
Theoretical top extention: = (9*1*9.8)/3000=0.02943
Theoretical top spring length = 0.3+0.02943=0.32943
Theoretical bottom extention = (1*9.8)/3000=0.00327
Theoretical bottom spring length = 0.3+0.00327=0.30327

Measurement                                       Theoretical                                     Actual
Top Spring Length                                 0.32943                                         0.32944
Bottom Spring Length                              0.30327                                         0.30327

The measured results are almost identical to the theoretical calculations. The top spring strewches more because it supports the weight of all the points below it while the bottom one only has to support one and so streches less. This validates the implementation of Hooke's Law.


Part 4: Altitude Stablisation

The drone was tested at 3 different angles without any boxes.The drone has a mass of 5kg while the rope has a mass of 9kg. 
The theoretical thrust was calculated using: T = mg/cos(A)
(m=mass, g=acceleration due to gravity, A=tilt angle)

Tilt Angle                               Expected Thrust                             Actual Thrust                            Altitude Error
0                                        137.2                                       137.12                                   0.0066m
16.63                                    143.19                                      143.46                                   0.0043m
50                                       213.44                                      216.03                                   0.0530m

The actual thrust closely matches the theoretical thrust at all three angles. As the tilt angle increases, the thrust increases to compensate for the reduced vertical component of the force. The maximum altitude error was 0.053m. This demonstrates that the the drone mantains approximately the same altitude even when tilted.


Part 4: Downward Acceleration

A 100kg crate was picked up using the magnet. The drone initially decended due to additional weight. 
The theoretical acceleration before thrust compensation was calculated using Newton's Second Law:
a = F/m
a = -(100*9.8)/(5+9+100)
a = -8.5965m/s^2

The maximum measured downward acceleration was -6.6688 m/s^2. The difference between theoretical and measured values can be explained by the elasticity of the rope and the altitude controller gradually in creasing thrust. The experiment successfully demonstrates that the drone initially accelerates downwards when additional weight is attached.


Part 6: Rope Force

The theoretical force acting on the top spring was calculated using the combined weight of the points and the attached box.
F = (rope mass+crate mass)*g

Crate mass                                           Theoretical Force
No Crate                                             88.2N
10kg                                                 186.2N
50kg                                                 578.2N
100kg                                                1068.2N

Without an attached crate, the measured downward spring force was 88.3117 N.An additional test was performed with a suspended crate to check the rope force under load.


Part 6: Breaking Force

The rope breaking mechanism was tested using a 100 kg crate. The maximum allowed force was initially set to 1500 N. The theoretical static force acting on the top spring was 1068.2N, which is below the breaking limit. The maximum allowed force was then reduced to 1000 N to test the breaking mechanism. When the breaking limit is exceeded, the spring force between the affected vertices is disabled, the connecting line disappears and the lower section of the rope falls freely. The Game Over screen is displayed after a short delay. After testing, the maximum allowed force was restored to 2200 N.