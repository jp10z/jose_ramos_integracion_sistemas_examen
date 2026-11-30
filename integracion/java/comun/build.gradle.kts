plugins { `java-library` }

dependencies {
    api(libs.jakarta.jms.api)
    runtimeOnly(libs.artemis.client)
    api(libs.jakarta.jaxb.api)
    runtimeOnly(libs.jaxb.runtime)
    api(libs.slf4j.api)
    runtimeOnly(libs.logback.classic)
}
