plugins {
    id("org.gradle.toolchains.foojay-resolver-convention") version "1.0.0"
}

rootProject.name = "aukan-integracion"

include("comun")
include("bridge-artemis")
include("adapter-control-acceso")
include("adapter-agenda")
