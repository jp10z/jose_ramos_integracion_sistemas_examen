plugins { application }

dependencies {
    implementation(project(":comun"))
    implementation(libs.gson)
}

application {
    mainClass = "cl.aukangym.integracion.controlacceso.AdapterControlAccesoApp"
    applicationDefaultJvmArgs = listOf("-Dfile.encoding=UTF-8")
}
