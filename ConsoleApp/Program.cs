// See https://aka.ms/new-console-template for more information
using System.Diagnostics;
using System.Text.Json;
using TEXTER.Domain;
using TEXTER.Logic.Phases._01_Preprocessing;
using TEXTER.Logic.Phases._01a_Sentence_IDs;
using TEXTER.Logic.Phases._01c_Validate_entities;
using TEXTER.Logic.Phases._02_Resolve_entities;
using TEXTER.Logic.Phases._03_Lemmatize_relation_verbs;
using TEXTER.Logic.Phases._04_Resolve_relations;
using TEXTER.Logic.Phases._05_Resolve_errors;
using TEXTER.Logic.Pipeline;


PipelineContext context = new("A clinical research organization manages observational medical studies conducted across multiple hospitals.\r\n\r\nEach study has a study code, title, start date, and end date. It's conducted at one hospital. Each hospital has a hospital identifier, name, city, and accreditation level.\r\n\r\nHospitals employ medical staff involved in studies. He/she has a staff ID, full name, role, and years of experience. A staff member may participate in one study at a time, but each study can have multiple members participating.\r\n\r\nA study defines several patient cohorts. Each cohort has a cohort ID, description, and inclusion criteria. Each cohort is associated with exactly one study.\r\n\r\nPatients are enrolled into cohorts. Each patient has a patient ID, date of birth, gender, and registration date. A cohort may include many patients, while each patient is enrolled in exactly one cohort.\r\n\r\nDuring a study, patients attend clinical visits. Each visit has a visit ID, visit date, and visit type. A patient may have many visits.\r\n\r\nAt each visit, clinical measurements are recorded. Each measurement has a measurement ID, measurement type, value, and unit. A visit may record many measurements.\r\n\r\nLaboratory tests are ordered for patients. Each laboratory test has a test ID, test name, test category. A patient may have many laboratory tests ordered.\r\n\r\nMedications are prescribed to patients as part of a study. Each medication has a medication ID, name, dosage form, and active substance.\r\nEach patient has a prescription for studied medication. One patient can have multiple prescription during study. For each prescription dosage and adverse events are noted.");

for (int i = 0; i < 3; i++)
{


    IPipelinePhase[] phases =
    [
        new _01aSetSentenceIDs(),
        new _01Preprocessing(),
        new _01cValidateEntityCandidates(),
        new _02ResolveEntities(),
        new _03LemmatizeRelationVerbs(),
        new _04ResolveRelations(),
        new _05ResolveErrors()
    ];

    PipelineRunner runner = new(phases);
    await runner.Run(context);

    var model = context.CurrentModel;
    model.Print(context);
}

Console.ReadLine();

