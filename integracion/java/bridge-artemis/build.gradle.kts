plugins { application }

dependencies {
    implementation(project(":comun"))
}

application {
    mainClass = "cl.aukangym.integracion.bridge.BridgeMsmqArtemisApp"
    applicationDefaultJvmArgs = listOf("-Dfile.encoding=UTF-8")
}
